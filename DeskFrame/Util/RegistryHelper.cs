using Microsoft.Win32;
using System.Diagnostics;
using System.Globalization;

public class RegistryHelper
{
    public string regKeyName;
    public RegistryHelper(string regkeyname)
    {
        this.regKeyName = regkeyname;
    }
    public void WriteToRegistry(string keyName, object? value, Instance instance)
    {
        try
        {
            if (string.IsNullOrEmpty(instance.Name))
            {
                Debug.WriteLine("Instance is null reg not writen");
                return;
            }
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(instance.GetKeyLocation()))
            {
                key.SetValue(keyName, NormalizeRegistryValue(value));
            }
            //  Debug.WriteLine($"wrote key: {keyName}\t value: {value}\nto: {instance.GetKeyLocation()}");
        }
        catch (Exception ex) { Debug.WriteLine($"WriteToRegistry failed ({instance.Name}/{keyName}): {ex.Message}"); }
    }
    public void WriteMultiLineTupleRegistry(string keyName, List<Tuple<string, string>> list, Instance instance)
    {

        if (string.IsNullOrWhiteSpace(keyName))
        {
            return;
        }

        if (instance == null || string.IsNullOrWhiteSpace(instance.Name))
        {
            Debug.WriteLine("Instance is null reg not written");
            return;
        }
        try
        {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(instance.GetKeyLocation()))
            {
                string[] values;

                if (list == null || list.Count == 0)
                {
                    values = Array.Empty<string>();
                }
                else
                {
                    values = list.Select(t => $"{t.Item1},{t.Item2}").ToArray();
                }
                key.SetValue(keyName, values, RegistryValueKind.MultiString);
            }
        }
        catch (Exception ex) { Debug.WriteLine($"WriteMultiLineTupleRegistry failed ({instance.Name}/{keyName}): {ex.Message}"); }
    }

    public void WriteMultiLineRegistry(string keyName, List<string> list, Instance instance)
    {
        try
        {
            if (string.IsNullOrEmpty(instance?.Name))
            {
                Debug.WriteLine("Instance is null reg not written");
                return;
            }
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(instance.GetKeyLocation()))
            {
                if (list == null || list.Count == 0)
                {
                    key.SetValue(keyName, new string[0], RegistryValueKind.MultiString);
                }
                else
                {
                    key.SetValue(keyName, list.ToArray(), RegistryValueKind.MultiString);
                }
            }
        }
        catch (Exception ex) { Debug.WriteLine($"WriteMultiLineRegistry failed ({instance?.Name}/{keyName}): {ex.Message}"); }
    }

    public void WriteIntArrayToRegistry(string keyName, int[]? values, Instance instance)
    {
        try
        {
            if (string.IsNullOrEmpty(instance?.Name))
            {
                Debug.WriteLine("Instance is null reg not writen");
                return;
            }
            if (values == null)
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(instance.GetKeyLocation()))
                {
                    key.SetValue(keyName, "");
                }
                return;
            }
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(instance.GetKeyLocation()))
            {
                key.SetValue(keyName, string.Join(",", values));
            }
        }
        catch (Exception ex) { Debug.WriteLine($"WriteIntArrayToRegistry failed ({instance?.Name}/{keyName}): {ex.Message}"); }
    }
    public void WriteToRegistryRoot(string keyName, object? value)
    {
        try
        {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey($"SOFTWARE\\{regKeyName}"))
            {
                key.SetValue(keyName, NormalizeRegistryValue(value));
            }
        }
        catch (Exception ex) { Debug.WriteLine($"WriteToRegistryRoot failed ({regKeyName}/{keyName}): {ex.Message}"); }
    }
    public bool KeyExists(string keyName, Instance instance)
    {
        try
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(instance.GetKeyLocation())!)
            {
                if (key != null)
                {
                    if (key.GetValue(keyName) != null)
                    {
                        Debug.WriteLine($"exists: {keyName},{key.GetValue(keyName)}");

                        return true;
                    }
                }
            }
            Debug.WriteLine($"doesnt exist: {keyName}");
            return false;
        }
        catch
        {
            Debug.WriteLine($"error opening HKCU\\SOFTWARE\\{regKeyName}, {keyName}");
            return false;
        }
    }

    public bool KeyExistsRoot(string keyName)
    {
        try
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey($"SOFTWARE\\{regKeyName}")!)
            {
                if (key != null)
                {
                    if (key.GetValue(keyName) != null)
                    {
                        Debug.WriteLine($"exists: {keyName},{key.GetValue(keyName)}");

                        return true;
                    }
                }
            }
            Debug.WriteLine($"doesnt exist: {keyName}");
            return false;
        }
        catch
        {
            Debug.WriteLine($"error opening HKCU\\SOFTWARE\\{regKeyName}, {keyName}");
            return false;
        }
    }
    public object? ReadKeyValueRoot(string keyName)
    {
        try
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey($"SOFTWARE\\{regKeyName}")!)
            {
                if (key != null)
                {
                    object value = key.GetValue(keyName)!;
                    if (value != null)
                    {
                        if (value is bool)
                        {
                            Debug.WriteLine($"returned bool for {keyName}");
                            return (bool)value;
                        }
                        else if (bool.TryParse(value.ToString(), out bool boolValue))
                        {
                            Debug.WriteLine($"returned Parsed bool for {keyName}");
                            return boolValue;
                        }
                        else
                        {
                            Debug.WriteLine($"returned string for {keyName}");
                            return (string)value;
                        }

                    }
                }
            }
            Debug.WriteLine($"couldn't return for {keyName}");
            return null;
        }
        catch (Exception ex)
        {
            Debug.WriteLine("Error ReadKeyValueRoot: " + ex.Message);
            return null;
        }
    }
    public object? ReadKeyValueRootInt(string keyName)
    {
        try
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey($"SOFTWARE\\{regKeyName}")!)
            {
                if (key != null)
                {
                    var raw = key.GetValue(keyName);
                    if (raw != null)
                    {
                        return Int32.Parse(Convert.ToString(raw)!);
                    }
                }
            }

            Debug.WriteLine($"couldn't return value for {keyName}");
            return null;
        }
        catch (Exception ex)
        {
            Debug.WriteLine("Error ReadKeyValueRootInt: " + ex.Message);
            return null;
        }
    }

    public void AddToAutoRun(string appName, string appPath)
    {
        try
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true)!)
            {
                key.SetValue(appName, appPath);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine("Error adding to autorun: " + ex.Message);
        }
    }

    public void RemoveFromAutoRun(string appName)
    {
        try
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true)!)
            {
                key.DeleteValue(appName, false);
            }

        }
        catch (Exception ex)
        {
            Debug.WriteLine("Error removing from autorun: " + ex.Message);
        }
    }



    public static object NormalizeRegistryValue(object? value)
    {
        // Doubles must round-trip identically across locales: write "R" invariant
        // strings instead of culture-dependent REG_SZ conversions.
        if (value is double d) return d.ToString("R", CultureInfo.InvariantCulture);
        if (value is float f) return f.ToString("R", CultureInfo.InvariantCulture);
        return value!;
    }

    public static bool TryParseDouble(string? text, out double result)
    {
        if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out result)) return true;
        return double.TryParse(text, out result);
    }

}

