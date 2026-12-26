using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using RimeLib.Cmd.Attributes;
using RimeLib.Frostbite.Core;

namespace RimeLib.Cmd
{
    /// <summary>
    /// General use utilities for dealing with commands
    /// </summary>
    public static class CommandUtils
    {
        public static IEnumerable<string> ParseArguments(string p_Input)
        {
            var s_Input = p_Input.Trim();

            if (string.IsNullOrWhiteSpace(s_Input))
                yield break;

            var s_CurrentArg = "";
            var s_InQuotedArg = false;

            foreach (var s_Char in s_Input)
            {
                // We found a space.
                if (s_Char == ' ')
                {
                    if (!s_InQuotedArg)
                    {
                        // If we're not parsing a quoted string then return the currently parsed argument
                        // unless it's empty. This will happen when there's consecutive spaces between arguments.
                        if (string.IsNullOrWhiteSpace(s_CurrentArg))
                            continue;

                        yield return s_CurrentArg;
                        s_CurrentArg = "";
                        
                        continue;
                    }
                    else
                    {
                        // Otherwise just add the space to the current argument.
                        s_CurrentArg += s_Char;
                        continue;
                    }
                }

                // We found a double quote character.
                if (s_Char == '"')
                {
                    // If the last character was the escape character then remove the escape character and
                    // add the double quotes to the parsed argument.
                    if (s_CurrentArg.Length > 0 && s_CurrentArg[s_CurrentArg.Length - 1] == '\\')
                    {
                        s_CurrentArg = s_CurrentArg.Substring(0, s_CurrentArg.Length - 1);
                        s_CurrentArg += s_Char;

                        continue;
                    }

                    // If we are parsing a quoted argument then we're done with it.
                    if (s_InQuotedArg)
                    {
                        // Return it and reset our state.
                        yield return s_CurrentArg;
                        s_CurrentArg = "";
                        s_InQuotedArg = false;

                        continue;
                    }

                    // Otherwise, if this is the first quote we're seeing we may have to return any previous pending argument.
                    if (!string.IsNullOrWhiteSpace(s_CurrentArg))
                        yield return s_CurrentArg;
                    
                    // Then update our state to reflect we're now parsing a quoted argument.
                    s_CurrentArg = "";
                    s_InQuotedArg = true;

                    continue;
                }

                // If we did not encounter any special character simply append it to the parsed argument.
                s_CurrentArg += s_Char;
            }

            // We're done going through the input string. If we have anything pending then return it.
            if (!string.IsNullOrWhiteSpace(s_CurrentArg))
                yield return s_CurrentArg;
        }

        public static string PascalCaseToSnakeCase(string p_String)
        {
            var s_Command = "";

            foreach (var s_Char in p_String)
            {
                if (!char.IsUpper(s_Char))
                {
                    s_Command += s_Char;
                    continue;
                }

                if (s_Command.Length > 0)
                    s_Command += "_";

                s_Command += char.ToLowerInvariant(s_Char);
            }

            return s_Command;
        }

        public static string GetCommandName<T>() where T : Command
        {
            return GetCommandName(typeof(T));
        }

        public static string GetCommandName(Type p_CommandType)
        {
            var s_Name = p_CommandType.Name;

            // Trim "Command" suffix.
            if (s_Name.EndsWith("Command"))
                s_Name = s_Name.Substring(0, s_Name.Length - "Command".Length);

            // If the string is now empty it means that the class name was "Command", so just return that.
            if (string.IsNullOrWhiteSpace(s_Name))
                return "command";

            return PascalCaseToSnakeCase(s_Name);
        }

        public static IEnumerable<Tuple<PropertyInfo, CommandArgumentAttribute>> GetCommandArguments(Type p_Type)
        {
            // Get only properties that have the argument attribute defined
            // and sort them by their order.
            var s_Properties = from s_Property in p_Type.GetProperties()
                where Attribute.IsDefined(s_Property, typeof(CommandArgumentAttribute))
                orderby s_Property.GetCustomAttribute<CommandArgumentAttribute>()!.Order
                select s_Property;

            foreach (var s_Property in s_Properties)
            {
                var s_Attribute = s_Property.GetCustomAttribute<CommandArgumentAttribute>();
                yield return new Tuple<PropertyInfo, CommandArgumentAttribute>(s_Property, s_Attribute!);
            }
        }

        public static void PopulateCommandArguments(Command p_Command, string[] p_Arguments)
        {
            var s_Properties = GetCommandArguments(p_Command.GetType()).ToArray();

            for (var i = 0; i < s_Properties.Length; ++i)
            {
                var (s_Property, s_Attribute) = s_Properties[i];

                // Check if we're out of arguments while expecting to find one.
                if (i + 1 >= p_Arguments.Length)
                {
                    if (s_Attribute.Optional)
                        return;

                    throw new Exception($"Missing value for required argument '{PascalCaseToSnakeCase(s_Property.Name)}'.");
                }

                var s_Argument = p_Arguments[i + 1];

                // An optional path that is left out before a later argument is written empty, which no path is.
                if (s_Argument.Length == 0 && s_Attribute.Optional && typeof(FileSystemInfo).IsAssignableFrom(s_Property.PropertyType))
                    continue;

                // Parse this argument.
                var s_Value = ParseArgument(s_Argument, s_Property);
                s_Property.SetValue(p_Command, s_Value);
            }
        }

        /// <summary>The line that runs a command as it is, without the optional arguments at its end that have their defaults.</summary>
        public static string Format(Command p_Command)
        {
            var s_Defaults = Activator.CreateInstance(p_Command.GetType());
            var s_Arguments = GetCommandArguments(p_Command.GetType()).ToList();
            while (s_Arguments.Count > 0 && s_Arguments[^1] is var (s_Last, s_Attribute) && s_Attribute.Optional && Equals(s_Last.GetValue(p_Command), s_Last.GetValue(s_Defaults)))
                s_Arguments.RemoveAt(s_Arguments.Count - 1);

            return string.Join(' ', s_Arguments.Select(p_A => FormatArgument(p_A.Item1.GetValue(p_Command))).Prepend(GetCommandName(p_Command.GetType())));
        }

        private static string FormatArgument(object? p_Value)
        {
            var s_Text = p_Value switch
            {
                bool s_Bool => s_Bool ? "true" : "false",
                // A separator before the closing quote would escape it.
                DirectoryInfo s_Directory => Path.TrimEndingDirectorySeparator(s_Directory.ToString()),
                _ => Convert.ToString(p_Value, CultureInfo.InvariantCulture) ?? "",
            };
            s_Text = s_Text.Replace("\"", "\\\"");
            return s_Text.Length == 0 || s_Text.Contains(' ') ? $"\"{s_Text}\"" : s_Text;
        }

        public static bool IsPropertySupported(PropertyInfo p_Property)
        {
            if (p_Property.PropertyType.IsArray)
                return false;
            
            // For class types we only support FileInfo, DirectoryInfo, GUID and String.
            if (p_Property.PropertyType.IsClass)
            {
                if (p_Property.PropertyType == typeof(DirectoryInfo))
                    return true;

                if (p_Property.PropertyType == typeof(FileInfo))
                    return true;

                if (p_Property.PropertyType == typeof(string))
                    return true;

                if (p_Property.PropertyType == typeof(GUID))
                    return true;

                return false;
            }

            // We support enums.
            if (p_Property.PropertyType.IsEnum)
                return true;

            // Other than the above, we only support primitives.
            return p_Property.PropertyType.IsPrimitive;
        }

        public static List<string> AutoCompleteEnum(Type p_EnumType, string p_Value)
        {
            var s_Suggestions = new List<string>();

            foreach (var s_Name in Enum.GetNames(p_EnumType))
                if (s_Name.StartsWith(p_Value))
                    s_Suggestions.Add(s_Name.Substring(p_Value.Length));

            return s_Suggestions;
        }

        public static List<string> AutoCompleteDirectory(string p_Value)
        {
            var s_Suggestions = new List<string>();

            // See if the current value is pointing to some valid directory and that there's at least one character entered.
            var s_Directory = Path.GetDirectoryName(p_Value);

            if (s_Directory == null)
                return s_Suggestions;

            if (!Directory.Exists(s_Directory))
                return s_Suggestions;

            if (s_Directory == p_Value ||
                s_Directory + Path.DirectorySeparatorChar == p_Value ||
                s_Directory + Path.AltDirectorySeparatorChar == p_Value)
                return s_Suggestions;

            var s_NormalizedPath = p_Value.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar).ToLowerInvariant();

            foreach (var s_Entry in Directory.GetDirectories(s_Directory))
            {
                // Normalize entry for comparison.
                var s_NormalizedEntry = s_Entry.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar).ToLowerInvariant();

                if (s_NormalizedEntry.StartsWith(s_NormalizedPath))
                    s_Suggestions.Add(s_Entry.Substring(p_Value.Length));
            }

            return s_Suggestions;
        }

        public static List<string> AutoCompleteFile(string p_Value)
        {
            var s_Suggestions = new List<string>();

            // See if the current value is pointing to some valid directory and that there's at least one character entered.
            var s_Directory = Path.GetDirectoryName(p_Value);

            if (s_Directory == null)
                return s_Suggestions;

            if (!Directory.Exists(s_Directory))
                return s_Suggestions;

            if (s_Directory == p_Value ||
                s_Directory + Path.DirectorySeparatorChar == p_Value ||
                s_Directory + Path.AltDirectorySeparatorChar == p_Value)
                return s_Suggestions;

            var s_NormalizedPath = p_Value.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar).ToLowerInvariant();

            foreach (var s_Entry in Directory.GetFileSystemEntries(s_Directory))
            {
                // Normalize entry for comparison.
                var s_NormalizedEntry = s_Entry.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar).ToLowerInvariant();

                if (!s_NormalizedEntry.StartsWith(s_NormalizedPath))
                    continue;

                if (Directory.Exists(s_Entry))
                    s_Suggestions.Add(s_Entry.Substring(p_Value.Length) + Path.DirectorySeparatorChar);
                else
                    s_Suggestions.Add(s_Entry.Substring(p_Value.Length));
            }

            return s_Suggestions;
        }

        private static object ParseArgument(string p_Value, PropertyInfo p_Property)
        {
            if (p_Property.PropertyType.IsArray)
                throw new Exception("Array properties are not supported.");

            // For class types we only support FileInfo, DirectoryInfo, GUID, and String.
            if (p_Property.PropertyType.IsClass)
            {
                if (p_Property.PropertyType == typeof(DirectoryInfo))
                    return new DirectoryInfo(p_Value);

                if (p_Property.PropertyType == typeof(FileInfo))
                    return new FileInfo(p_Value);

                if (p_Property.PropertyType == typeof(string))
                    return p_Value;

                if (p_Property.PropertyType == typeof(GUID))
                    return new GUID(p_Value);

                throw new Exception($"Tried parsing command argument '{PascalCaseToSnakeCase(p_Property.Name)}' of unsupported type '{p_Property.PropertyType.Name}'.");
            }

            // Handle enums.
            if (p_Property.PropertyType.IsEnum)
                return Enum.Parse(p_Property.PropertyType, p_Value, true);

            // Other than the above, we only support primitives.
            if (!p_Property.PropertyType.IsPrimitive)
                throw new Exception($"Tried parsing command argument '{PascalCaseToSnakeCase(p_Property.Name)}' of unsupported type '{p_Property.PropertyType.Name}'.");

            // Scripts always write numbers with '.' as the decimal separator, so parse with the
            // invariant culture. A locale that reads '.' as a thousands separator would turn "67.0"
            // into 670.
            return Convert.ChangeType(p_Value, p_Property.PropertyType, CultureInfo.InvariantCulture);
        }
    }
}
