// Class.cs
public class CustomLanguage
{
    public static void Execute(string code)
    {
        var lines = code.Split('\n');
        var variables = new Dictionary<string, int>();

        for (int idx = 0; idx < lines.Length; idx++)
        {
            string line = lines[idx].Trim();

            if (line.StartsWith("int "))
            {
                var parts = line.Split('=', ';');
                string varName = parts[0].Trim().Substring(4);
                int value = int.Parse(parts[1].Trim());
                variables[varName] = value;
            }
            else if (line.StartsWith("while(") || line.StartsWith("while ("))
            {
                int startIdx = line.IndexOf('(');
                int endIdx = line.IndexOf(')');
                string condition = line.Substring(startIdx + 1, endIdx - startIdx - 1);

                string[] condParts = condition.Split(new[] { '<', '>', '=', '!' }, StringSplitOptions.RemoveEmptyEntries);
                string varName = condParts[0].Trim();
                string op = condition.Contains("<") ? "<" : condition.Contains(">") ? ">" : "==";
                int compareValue = int.Parse(condParts[1].Trim());

                while (true)
                {
                    int currentVar = variables[varName];
                    bool conditionMet = false;

                    if (op == "<") conditionMet = currentVar < compareValue;
                    else if (op == ">") conditionMet = currentVar > compareValue;
                    else if (op == "==") conditionMet = currentVar == compareValue;

                    if (!conditionMet) break;

                    idx++;
                    while (idx < lines.Length && lines[idx].Trim() != "}")
                    {
                        string innerLine = lines[idx].Trim();
                        if (innerLine.StartsWith("Console.WriteLine("))
                        {
                            int startParen = innerLine.IndexOf('(');
                            int endParen = innerLine.LastIndexOf(')');
                            string arg = innerLine.Substring(startParen + 1, endParen - startParen - 1);

                            if (variables.ContainsKey(arg))
                                Console.WriteLine(variables[arg]);
                            else
                                Console.WriteLine(arg);
                        }
                        else if (innerLine.Contains("--"))
                        {
                            string decVar = innerLine.Substring(0, innerLine.IndexOf('-')).Trim();
                            variables[decVar]--;
                        }
                        idx++;
                    }
                    break;
                }
            }
            else if (line.Contains("input()"))
            {
                string varName = line.Split('=')[0].Trim().Substring(4);
                variables[varName] = int.Parse(Console.ReadLine());
            }
        }
    }
}