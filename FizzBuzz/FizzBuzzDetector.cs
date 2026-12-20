namespace FizzBuzz
{
public class FizzBuzzDetector
{
   public static string GetOverlappings(string input)
{
    string output="";
    int wordCount=0;

    int alphanumericCharCount = 0;
    int splittingLength = GetSplittingLength(input);
    string[] splittingString=GetSplittingString(splittingLength,input);
    for (int i = 0; i < splittingString.Length; i++)
    {
        bool isCurrentCharAlphanumeric = CheckAlphanumeric(splittingString[i][0]);
        bool isNextCharAlphanumeric=(i < splittingString.Length-1)? CheckAlphanumeric(splittingString[i+1][0]):false;
        if (isCurrentCharAlphanumeric && !isNextCharAlphanumeric)
        {
           alphanumericCharCount++;

            if(alphanumericCharCount%3==0 && alphanumericCharCount%5==0)
            {
                output+="FizzBuzz";
                wordCount++;
            }
            else if(alphanumericCharCount%3==0)
            {
                output+="Fizz";
                wordCount++;
            }
            else if(alphanumericCharCount%5==0)
            {
                output+="Buzz";
                wordCount++;
            }
            else
            {
                output+=splittingString[i];
            }
        }
        else
        {
            output+=splittingString[i];
        }

            
    }

    return "output string:\n"+output+"\n\ncount: "+wordCount;
}

private static string[] GetSplittingString(int length,string input)
{
    string[] strings = new string[length];
    int count = 0;
    string alphanumeric = "";
    string nonAlphanumeric = "";
    for (int i = 0; i < input.Length; i++)
    {
        char c = input[i];
        if (!CheckAlphanumeric(c))
        {
           if(alphanumeric != "")
           {
           strings[count]=alphanumeric;
           count++;
           alphanumeric="";
           }

           nonAlphanumeric+=c;
           strings[count]=nonAlphanumeric;
           count++;
           nonAlphanumeric="";
           
        }
        else
        {
            alphanumeric+= c;
            if(i==input.Length-1)
            {
              strings[count]=alphanumeric;
            }
        }
    }
    return strings;
}

private static int GetSplittingLength(string input)
{
    int count = 0;
    for (int i = 0; i < input.Length; i++)
    {
        bool isCurrentCharAlphanumeric = CheckAlphanumeric(input[i]);
        bool isNextCharAlphanumeric=(i < input.Length-1)? CheckAlphanumeric(input[i+1]):false;
        if (isCurrentCharAlphanumeric && !isNextCharAlphanumeric)
        {
           count++;
        }
        if (!isCurrentCharAlphanumeric)
        {
           count++;
        }
    }
    return count;
}


private static bool CheckAlphanumeric(char c)
{
    return (c >= 'A' && c <= 'Z') ? true :
           (c >= 'a' && c <= 'z') ? true :
           (c >= '0' && c <= '9') ? true :
           (c == '\'') ? true :
          false;
}

}

}