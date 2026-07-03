using System.Text.RegularExpressions;

public static class BlockSplitter {
    
    private static readonly Regex Block4Regex = 
        new(@"\{4:(?<body>.*?)-\}", RegexOptions.Singleline | RegexOptions.Compiled);


     // Pulls just block 4 (the actual message content) out of the full SWIFT envelope.
     public static string ExtractBlock4(string rawMessage) {
        var match = Block4Regex.Match(rawMessage);
        return match.Success ? match.Groups["body"].Value : rawMessage;
     }
}