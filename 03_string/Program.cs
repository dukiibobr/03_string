
using System.Diagnostics.Tracing;
using System.Globalization;
using System.Text;

//string name="John";
//string lname="Marston";
//string fullname=$"{name} {lname}";

//Console.WriteLine(fullname);

//char[] letters = {'h','e', 'l', 'l', 'o'};

//string greeting = new string(letters);

//Console.WriteLine($"greeting: {greeting}" );


//string[] words = {"Hello", "World", "!"};
//foreach (string word in words)
//{
//    Console.Write(word+" ");
//}

//Console.WriteLine("-=----==--=-=-=-=-=--=-=-=-=-=-");

//string sentence = string.Join("-", words);
//Console.WriteLine(sentence);


//string[]splitWords=sentence.Split("-");

//foreach (var item in splitWords)
//{
//    Console.Write(item+" ");
//}


//string line = "Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the industry's standard dummy text ever since 1966, when designers at Letraset and James Mosley, the librarian at St Bride Printing Library in London, took a 1914 Cicero translation and scrambled it to make dummy text for Letraset's Body Type sheets.\r\n ";
//string[]splitLine=line.Split(new char[] { ' ', '\n', '.', ',', '!', '?' },StringSplitOptions.RemoveEmptyEntries);

//Console.WriteLine($"size: {splitLine.Length}");
//foreach (var item in splitLine)
//{
//    Console.WriteLine($"|{item}|");
//}

//DateTime dateTime = DateTime.Now;
//Console.WriteLine(dateTime);
//Console.WriteLine(dateTime.ToShortTimeString());
//Console.WriteLine(dateTime.ToLongTimeString());

//Console.WriteLine(dateTime.ToString("dd-:MM:yyyy"));


//DateTime vacation = new DateTime(2026, 12, 18);

//TimeSpan difference=vacation - dateTime;
//Console.WriteLine(difference);

//Console.WriteLine($"millisecods: {difference.Milliseconds}");
//Console.WriteLine($"sec: {difference.Seconds}");
//Console.WriteLine($"min: {difference.Minutes}");
//Console.WriteLine($"h: {difference.Hours}");
//Console.WriteLine($"d: {difference.Days}");


//Console.WriteLine($"all in seconds: {difference.TotalSeconds}");
//Console.WriteLine($"all in h: {difference.TotalHours}");


//dateTime=dateTime.AddDays(17);
//dateTime=dateTime.AddHours(7);
//dateTime=dateTime.AddMinutes(54);
//dateTime=dateTime.AddSeconds(20);
//Console.WriteLine(dateTime);



//decimal money = 35.08m;
//CultureInfo culture = new CultureInfo("zh-HK");
//Console.WriteLine(money);
//Console.WriteLine($"{ money:f2}");
//Console.WriteLine($"{ money:f4}");
//Console.WriteLine($"{ money:c4}");
//Console.OutputEncoding=System.Text.Encoding.UTF8;

//Console.WriteLine(Math.Round(money,2));
//Console.WriteLine($"Price of product: {money.ToString("C2",culture)}");


////========methods========

//string nullStr = null;

//if(nullStr != null)
//    nullStr.ToLower();

//nullStr?.ToLower();// null conditional operator

//string emptyStr = "";
//if(!string.IsNullOrEmpty(emptyStr)&&string.IsNullOrEmpty(nullStr))
//    Console.WriteLine("is null or empty");

//string str = "       ";
//if(string.IsNullOrWhiteSpace(str))
//    Console.WriteLine("is null or white space");

//string str1 = "text";
//string str2 = "test";

//if(string.Compare(str1,str2)==0)
//    Console.WriteLine("str1 and str2 are equal");
//else
//    Console.WriteLine("str1 and str2 are not equal");


//string str3="texting";
//if (str3.Contains("test"))
//    Console.WriteLine("yes");
//else
//    Console.WriteLine("no");

//string str4 = "brush";
//string substring = str4.Substring(1, 3);
//Console.WriteLine(substring);






//C / c
//Задаємо грошові одиниці , вказуючи кількість цифр після коми
//
//D / d
//Цілочисельний формат, де ми вказуємо максимальну кількість цифр (5)
//
//  00015
//  00155
//  01478
//  00587
//
//E / e
//Кількість цифр після коми
//
//F / f
//Кількість цифр після коми
//
//G / g
//Вибирає більш короткий варіант : F або E
//
//
//P / p
//Задает відображення знаку відсотків поряд з числом
//



//int number = 123;
//string result=String.Format("number: {0:d5}",number);
//Console.WriteLine(result);
//Console.WriteLine($"number: {number:d}");

//double num2 = 25.33;

//Console.WriteLine($"num2: {num2:f3}");


//long num3 = 123456789;
//string p1=String.Format("num3: {0:+# (###) ###-##-##}", num3);
//Console.WriteLine(p1);


//Console.WriteLine($"name: {"ivan",-20},Age: {23,15}");
//Console.WriteLine($"name: {"vera",-20},Age: {13,15}");


//string s1 = "hello";
//string s2 = "world";

//string s3 = s1 + " " + s2;
//string s4 = String.Concat(s3, "!!!");
//Console.WriteLine(s4);

//string line="hello world";
//Console.WriteLine(line.IndexOf('o'));
//Console.WriteLine(line.IndexOf("wor"));
//Console.WriteLine(line.IndexOf("f"));

//string str6= "  ?  hvjvjhcjjhio ";
//Console.WriteLine($"line after trimming: /{str6.Trim(new char[] { '?', ' ', '!' })}");







//-=-=--=-=-=-=-string builder=--=--=--=--=--=-=



//string str = "hello";
//Console.WriteLine($"size: {str.Length}");
//str+= " world";

//Console.WriteLine(str);

//StringBuilder builder= new StringBuilder();
//Console.WriteLine($"size: {builder.Length}");
//Console.WriteLine($"size: {builder.Capacity}");


//builder.Append("hello");
//builder.AppendLine("hello");

//Console.WriteLine(builder);
//Console.WriteLine($"size: {builder.Length}");
//Console.WriteLine($"size: {builder.Capacity}");

//string s1 = "hello";
//s1 = "hella";










//-=-=-=-=-=-=-=-=-=-=-DZ-=-=-=-=-=-=-=-=-=-=-=-
//1
//string text = "ohuwrgugwrhoewhguoegw";
//Console.Write("enter index of letter to enter word: ");
//string ie =Console.ReadLine();
//int index=int.Parse(ie);

//Console.Write("enter word: ");
//string enter = Console.ReadLine()!;

//string res=text.Insert(index, enter);
//Console.WriteLine(res);
//2

//Console.Write("enter text to check: ");
//string enter = Console.ReadLine()!;

//string reverse = "";
//for (int i = enter.Length-1; i >=0; i--)
//{
//reverse+=(enter[i]);
//}

//if (enter == reverse)
//    Console.WriteLine("palindrom");
//else
//    Console.WriteLine("not palindrome");

//3

//string text = "ohuwIUFYrgugwrIUHGOoehguoOGUIegw";

//int size = text.Length;
//double small=0;
//double big=0;

//for (int i = 0; i < size; i++)
//    if (char.IsLower(text[i]))
//        small++;

//for (int i = 0; i < size; i++)
//    if (char.IsUpper(text[i]))
//        big++;

//double percentS = (small / size)*100;
//double percentB = (big / size)*100;

//Console.WriteLine(text);
//Console.WriteLine();
//Console.WriteLine($"percent of small letters: {Math.Round(percentS)}");
//Console.WriteLine($"percent of big letters: {Math.Round(percentB)}");

//4substr

//string[]arr={ "apple", "fish", "coal" };

//Console.Write("enter length of word to change symbols: ");
//string ie = Console.ReadLine()!;
//int length=int.Parse(ie);

//for(int i=0; i<arr.Length; i++)
//{
//    if (arr[i].Length == length)
//    {
//       arr[i]= arr[i].Substring(0, arr[i].Length - 3)+"$$$";
//    }
//}

//foreach(string str in arr)
//{
//    Console.WriteLine(str);
//}

//5split

//string[] arr = { "apple", "fish", "coal" };

//Console.Write("enter number of the word: ");
//string ne = Console.ReadLine()!;
//int num = int.Parse(ne);

//if(num>=1 && num <= arr.Length)
//{
//    string word = arr[num - 1];
//    char letter = word[0];

//    Console.WriteLine($"word: {word}");
//    Console.WriteLine($"letter: {letter}");
//}
//else
//{
//    Console.WriteLine("error");
//}

//6split, join(*)

//string line = " dog fish  oak ";
//string[]splitLine=line.Split(new char[] { ' ', '\n', '.', ',', '!', '?' },StringSplitOptions.RemoveEmptyEntries);
//string joined=string.Join("*",splitLine);

//Console.WriteLine(joined);

//7string builder,contains

StringBuilder builder= new StringBuilder();

Console.WriteLine("enter words: ");
string enter;

do
{
    enter = Console.ReadLine()!;
    builder.Append(enter+" ");
} while (!enter.EndsWith("."));

string line = builder.ToString();

string[] splitLine = line.Split(new char[] { ' ', '\n', ',', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);
string joined = string.Join(", ", splitLine);

Console.WriteLine($"result: {joined}");



