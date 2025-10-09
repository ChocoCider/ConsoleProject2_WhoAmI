using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ConsoleProject2
{   
    struct Player
    {
        internal int x;
        internal int y;
        internal char playerChar;
    }
    struct Object
    {
        internal int x;
        internal int y;
        internal char ObjectChar { get; set; }
    }
    internal class Program
    {
        static Stopwatch watch = new Stopwatch();
        static Player player;
        static Object corpse;
        static Object drawer;
        static Object wardrobe;
        static Object mirror;
        static Object phone;
        static Object knife;
        static Object answer;

        static void Start()
        {
            watch.Start(); // 스톱워치 시작 (프레임 제어용)

            player.x = 23;              // 초기 플레이어 x 좌표
            player.y = 8;              // 초기 플레이어 y 좌표
            player.playerChar = '●';

            corpse.x = 23;              
            corpse.y = 9;
            corpse.ObjectChar = '○';    //시체 좌표

            drawer.x = 30;
            drawer.y = 15;
            drawer.ObjectChar = '■';    //서랍 좌표

            wardrobe.x = 49;
            wardrobe.y = 9;
            wardrobe.ObjectChar = '□';  //옷장 좌표

            mirror.x = 0;
            mirror.y = 9;
            mirror.ObjectChar = '▩'; //거울 좌표

            phone.x = 24;
            phone.y = 9;
            phone.ObjectChar = '§'; //핸드폰 좌표

            knife.x = 47;
            knife.y = 11;
            knife.ObjectChar = '†'; //흉기 좌표

            answer.x = 24;
            answer.y = 0;
            answer.ObjectChar = '※';// 해답 넣을 곳 좌표

        }

        static void Update()
        {
            if (watch.ElapsedMilliseconds >= 50) // 0.05초마다 실행
            {
                watch.Restart(); // 시간 초기화

                HandleInput();   // 키 입력 처리
                Render();        // 화면 렌더링

            }
        }
        static void HandleInput()
        {
            if (Console.KeyAvailable) // 키가 눌렸는지 확인
            {
                var key = Console.ReadKey(true); // 키 입력 읽기, true = 콘솔에 표시 안함

                if (key.Key == ConsoleKey.W && player.y > 0) player.y--; // 위 이동
                if (key.Key == ConsoleKey.S && player.y < Console.WindowHeight - 10) player.y++; // 아래 이동
                if (key.Key == ConsoleKey.A && player.x > 0) player.x--; // 왼쪽 이동
                if (key.Key == ConsoleKey.D && player.x < Console.WindowWidth - 1) player.x++; // 오른쪽 이동

                if (key.Key == ConsoleKey.Spacebar) // 스페이스바 입력 시 오브젝트와 상호작용
                {
                    if (player.x - corpse.x == 0 && player.y - corpse.y == 0) //시체 상호작용
                    {
                        bool answer = true;
                        Console.Clear();
                        Console.WriteLine("죽은 시체 같이 보인다\n 만져보시겠습니까 ?");
                        Console.WriteLine("1. 만져본다.");
                        Console.WriteLine("2. 만지지 않는다.");
                        string str = Console.ReadLine();
                        while (answer)
                        {
                            if (str == "1")
                            {
                                Console.Clear();
                                WriteText("아직 온기가 남아있다\n사망한지 얼마 안된듯 보인다.");
                                answer = false;
                            }
                            else if (str == "2")
                            {
                                Console.Clear();
                                WriteText("당신은 만지지 않고 떠났습니다.");
                                answer = false;
                            }
                            else
                            {
                                Console.Clear();
                                WriteText("제대로된 입력을 해주시길 바랍니다.");
                                return;
                            }
                        }
                    }

                    if (player.x - drawer.x == 0 && player.y - drawer.y == 0) // 서랍 상호작용
                    {
                        bool answer = true;
                        Console.Clear();
                        Console.WriteLine("서랍이 있다\n안을 확인해보시겠습니까 ?");
                        Console.WriteLine("1. 확인한다");
                        Console.WriteLine("2. 확인하지 않는다");
                        string str = Console.ReadLine();
                        while (answer)
                        {
                            if(str == "1")
                            {
                                Console.Clear();
                                WriteText("안에는 시체와 똑같이 생긴 사람과\n빨간 머리카락를 가진 익숙한 얼굴의 \n여성이 같이 찍혀있습니다.");
                                answer = false;
                            }
                            else if(str == "2")
                            {
                                Console.Clear();
                                WriteText("서랍의 위에 수면제라고 적힌 통이 있습니다.");
                                answer = false;
                            }
                            else
                            {
                                Console.Clear();
                                WriteText("제대로된 입력을 해주시길 바랍니다.");
                                return;
                            }
                        }
                    }
                    if(player.x - wardrobe.x == 0 && player.y - wardrobe.y == 0)// 옷장 상호작용
                    {
                        bool answer = true;
                        Console.Clear();
                        Console.WriteLine("옷장이 있다\n조사 해보시겠습니까 ?");
                        Console.WriteLine("1. 열어본다");
                        Console.WriteLine("2. 밑을 조사한다");
                        Console.WriteLine("3. 조사하지 않는다");
                        string str = Console.ReadLine();
                        while (answer)
                        {
                            if(str == "1")
                            {
                                Console.Clear();
                                WriteText("옷장을 열어보니 무언가 있었던 듯,\n옷이 눌린 모습이 보입니다.");
                                answer = false;
                            }
                            else if(str == "2")
                            {
                                Console.Clear();
                                WriteText("빨간 머리카락이 떨어져 있습니다.");
                                answer = false;
                            }
                            else if (str == "3")
                            {
                                Console.Clear();
                                WriteText("당신은 조사하지 않고 떠났습니다.");
                                answer = false;
                            }
                            else
                            {
                                Console.Clear();
                                WriteText("제대로된 입력을 해주시길 바랍니다.");
                                return;
                            }
                        }
                    }
                    if(player.x - mirror.x == 0 && player.y - mirror.y == 0)// 거울 상호작용
                    {
                        Console.Clear();
                        WriteText("당신이 비춰집니다.\n당신은 빨간 머리카락에 모자를 쓰고\n경찰이 입는 듯한 복장을 입고 있습니다.");
                    }
                    if (player.x - phone.x == 0 && player.y - phone.y == 0) // 핸드폰 상호작용
                    {
                        bool answer = true;
                        Console.Clear();
                        Console.WriteLine("핸드폰이 떨어져있다. 조사하시겠습니까 ?");
                        Console.WriteLine("1. 조사한다");
                        Console.WriteLine("2. 조사하지 않는다");
                        string str = Console.ReadLine();
                        while (answer)
                        {
                            if (str == "1")
                            {
                                Console.Clear();
                                WriteText("당신을 핸드폰에서 앨범을 확인했습니다.\n앨범에는 익숙한 빨간 머리의 여성이 다친 모습이\n많이 찍혀있습니다.");
                                answer = false;
                            }
                            else if (str == "2")
                            {
                                Console.Clear();
                                WriteText("동공인식 때문인지\n핸드폰 화면이 켜지고\n서랍의 사진과 같은 화면이 비춰집니다.");
                                answer = false;
                            }
                            else
                            {
                                Console.Clear();
                                WriteText("제대로된 입력을 해주시길 바랍니다.");
                                return;
                            }
                        }
                    }
                    if (player.x - knife.x == 0 && player.y - knife.y == 0) // 칼 상호작용
                    {
                        bool answer = true;
                        Console.Clear();
                        Console.WriteLine("피가 묻어 있는 칼이 있습니다.\n 만져보시겠습니까?");
                        Console.WriteLine("1. 만져본다.");
                        Console.WriteLine("2. 만지지 않는다.");
                        string str = Console.ReadLine();
                        while (answer)
                        {
                            if (str == "1")
                            {
                                Console.Clear();
                                WriteText("칼을 들어 만졌습니다.\n익숙한 그립감과 조금 끈적한 느낌이 듭니다.");
                                answer = false;
                            }
                            else if (str == "2")
                            {
                                Console.Clear();
                                WriteText("당신은 만지지 않았지만,\n칼의 모양이 익숙하다는 것을 알았습니다.");
                                answer = false;
                            }
                            else
                            {
                                Console.Clear();
                                WriteText("제대로된 입력을 해주시길 바랍니다.");
                                return;
                            }
                        }
                    }
                    if (player.x - answer.x == 0 && player.y - answer.y == 0) // 정답 입력 -> 엔딩 분기
                    {
                        bool answer = true;
                        Console.Clear();
                        Console.WriteLine("나는 어떤 사람입니까?");
                        Console.Write("나는 : ");
                        string str = Console.ReadLine();
                        while (answer)
                        {
                            if (str == "살인자")
                            {
                                Console.Clear();
                                WriteMainText("나는 살인자인가 ?");
                                WriteMainText("저 남자는 내가 죽인 것일까?\n아니면 다른 누군가가 죽였음에도\n내가 살인자로 지목이 된 것일까?");
                                WriteMainText("아무래도 상관 없다.\n나는 저 인간의 죽음을 바랐고,\n죽어야할 사람이 결국 죽었으니");
                                PowerWrite("나는 살인자가 맞을지도 모르지.");
                                Environment.Exit(0);
                                answer = false;
                            }
                            else if (str == "경찰")
                            {
                                Console.Clear();
                                WriteMainText("나는 경찰인가 ?");
                                WriteMainText("나는 사건 해결을 위해 온 경찰인가?\n그렇다면 왜 죽은 사람을 보고 기쁨을 느끼는 걸까\n죽은 이를 보고 슬픔을 가져야하지 않나?");
                                WriteMainText("하지만 저 사람은 내 여동생을 그렇게 해꼬지 했으니\n경찰 이전의 가족으로써 기쁨을 느끼는 걸지도\n하지만 그렇다고 내가 이런 생각을 가지는 것이\n정당화 되는 것은 아니겠지");
                                WriteMainText("저 사람이 내 가족을 그렇게 해치고\n그럼에도 뻔뻔하게 살아있는 것이 마음에 안들었으니\n이렇게 소홀하게 취조를 한걸지도 모르겠다");
                                PowerWrite("나는 경찰의 자격이 있는 것일지 고민해야겠어");
                                Environment.Exit(0);
                                answer = false;
                            }
                            else if (str == "경찰관") // 혹시 모르니 하나 더 추가해놓음
                            {
                                Console.Clear();
                                WriteMainText("나는 경찰인가 ?");
                                WriteMainText("나는 사건 해결을 위해 온 경찰인가?\n그렇다면 왜 죽은 사람을 보고 기쁨을 느끼는 걸까\n죽은 이를 보고 슬픔을 가져야하지 않나?");
                                WriteMainText("하지만 저 사람은 내 여동생을 그렇게 해꼬지 했으니\n경찰 이전의 가족으로써 기쁨을 느끼는 걸지도\n하지만 그렇다고 내가 이런 생각을 가지는 것이\n정당화 되는 것은 아니겠지");
                                WriteMainText("저 사람이 내 가족을 그렇게 해치고\n그럼에도 뻔뻔하게 살아있는 것이 마음에 안들었으니\n이렇게 소홀하게 취조를 한걸지도 모르겠다");
                                PowerWrite("나는 경찰의 자격이 있는 것일지 고민해야겠어");
                                Environment.Exit(0);
                                answer = false;
                            }
                            else if(str == "공조자")
                            {
                                Console.Clear();
                                WriteMainText("결국 해냈구나");
                                WriteMainText("싸늘하게 식어가는 시체를 바라보며 나는 읊조렸다\n범인이 누군지 나는 알고 있다.");
                                WriteMainText("하지만, 피해자가 가해자이고 가해자가 피해자라면?\n저 남자에게 그렇게 홀대받던 사람이 화를 못참고\n그를 살해한거라면 어떤가?");
                                WriteMainText("자기보호를 위해 사람을 죽이고\n들킬까봐 걱정하는 사람이\n저 남자를 죽인 살인마라면?\n그리 걱정할 필요는 없는데 말이야");
                                PowerWrite("범인은 없고 피해자 혼자 자살한거니까");
                                Environment.Exit(0);
                                return;
                            }
                            else if(str == " ")
                            {
                                Console.WriteLine("답을 다시 입력해 주십시요.");
                                Thread.Sleep(1000);
                                return;
                            }
                            else
                            {
                                Console.Clear();
                                WriteMainText("나는 그러한 인간이 맞을까?");
                                WriteMainText("나는 .. 누구지 ? 나는 뭐지?");
                                WriteMainText("나에게 떠오른 것은 내가 아니다.");
                                PowerWrite("그럼 도대체 나는 누구야?");
                                Environment.Exit(0);
                                return;
                            }
                        }
                    }


                }
            }
        }
        static void Render()
        {
            ClearScreenByFilling(); // 화면 지우기
            
            Console.SetCursorPosition(player.x, player.y); // 좌표 이동 <- 이쪽에서 플레이어 커서 포인트로 이동시키기 때문에 문제가 생기는거였음 이걸 플레이어 한정으로 만들어야 함.
            Console.Write(player.playerChar);              // 플레이어 출력
            Console.SetCursorPosition(corpse.x, corpse.y);
            Console.Write(corpse.ObjectChar);              // 시체 출력 
            Console.SetCursorPosition(drawer.x, drawer.y);
            Console.Write(drawer.ObjectChar);              // 서랍 출력
            Console.SetCursorPosition(wardrobe.x, wardrobe.y);
            Console.Write(wardrobe.ObjectChar);            // 옷장 출력
            Console.SetCursorPosition(mirror.x, mirror.y);
            Console.Write(mirror.ObjectChar);            // 거울 출력
            Console.SetCursorPosition(phone.x, phone.y);
            Console.Write(phone.ObjectChar);            // 핸드폰
            Console.SetCursorPosition(knife.x, knife.y);
            Console.Write(knife.ObjectChar);            // 핸드폰
            Console.SetCursorPosition(answer.x, answer.y);
            Console.Write(answer.ObjectChar);            // 핸드폰
            Console.Write("");
            UI();
        }
        static void UI()
        {
            Console.SetCursorPosition(0, 16);
            Console.WriteLine("======================================================");
            Console.SetCursorPosition(0, 17);
            Console.WriteLine("조작키");
            Console.SetCursorPosition(0, 18);
            Console.WriteLine("이동키 : WASD, 상호작용키 : Space\n다음으로 넘기기 : Enter");
            Console.SetCursorPosition(0, 20);
            Console.WriteLine("● : 플레이어");
            Console.SetCursorPosition(0, 21);
            Console.WriteLine("주위의 단서들을 보고 플레이어의 정체를 밝혀주세요");
            Console.SetCursorPosition(0, 22);
            Console.WriteLine("플레이어의 정체는 ※에서 입력할 수 있습니다.");

        }

        static void ClearScreenByFilling()
        {
            for (int i = 0; i < Console.WindowHeight; i++) // 세로 한 줄씩
            {
                Console.SetCursorPosition(0, i);                       // 줄 시작 위치
                Console.Write(new string(' ', Console.WindowWidth));   // 공백으로 채우기
            }
            Console.SetCursorPosition(0, 0); // 커서 원점으로 이동
        }

        #region TextCode
        public static void WriteText(string text)
        {
            Console.SetCursorPosition(0, 0);
            foreach (var i in text)
            {
                Console.Write(i);
                Thread.Sleep(50);
            }
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Press Enter");
            Console.WriteLine();

            Console.ReadLine();
        }
        public static void WriteMainText(string text)
        {
            foreach (var i in text)
            {
                Console.Write(i);
                Thread.Sleep(50);
            }
            Console.WriteLine();

            Console.ReadLine();
        }
        public static void PowerWrite(string text)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            foreach (var i in text)
            {
                Console.Write(i);
                Thread.Sleep(50);
            }
            Console.ResetColor();

            Console.ReadLine();

        }
        #endregion
        
        static void Main(string[] args)
        {
            bool Power = true;

            Console.SetWindowSize(50, 25); // 콘솔 창 크기 50x25으로 설정
            Console.CursorVisible = false; // 커서 숨김

            #region 시작화면
            Console.SetCursorPosition(0, 10);
            Console.WriteLine("==========================================");
            Console.WriteLine("           나는 범인을 알고 있다          ");
            Console.WriteLine("==========================================");
            Console.WriteLine();
            Console.WriteLine("Enter를 눌러 계속 진행해주세요.");
            Console.WriteLine();
            
            Console.ReadLine();
            
            Console.Clear();
            Console.SetCursorPosition(5, 10);
            string ThankTo = "이 게임은 '나는 그 남자를 죽이지 않았다\'에서\n영감을 받아 제작하게 되었습니다.\n좋은 작품 만들어주셔서 감사합니다.";
            WriteText(ThankTo);
            
            Console.Clear();
            #endregion
            //여기서 게임 시작하면 됨.
            #region 게임 배경
            WriteMainText("나는 누구인가?\n사람이라면 한 번쯤은 떠올려 볼 법한 내용이라 \n생각한다.");
            WriteMainText("하지만 나와 같은 상황에 놓이게 된다면,\n누구나 그런 생각을 할 것이다.");
            WriteMainText("눈 앞에는 어디서나 볼 수 있는 평범한 원룸\n그것에 불협화음을 일으키는듯 한 강렬한 피의 향기\n눈에 비치는 앞에는 피에 물들어 눈을 감은 사람\n그걸 비추는 생기를 잃은듯 깜빡이는 형광등");
            WriteMainText("앞에 쓰러진 사람은 누구인가?\n어째서 피를 흘리며 쓰러져 있을까?\n애초에 나는 왜 이런 곳에 있을까?\n혼란스럽다. 무언가 잘못되었는데\n어디서부터 잘못되었는지 모르겠다.");
            PowerWrite("나는 .. 누구인가?");
            #endregion
            
            Console.Clear();

            Start();

            while (Power)
            {

                Update();

            }
        }
    }

}