using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using SpartanDN;

namespace SpartanDN
{
    //adsssssssssssssssssssssssssssss
    internal class Base
    {
        static Items items = new Items();
        static Player player = new Player();
        static bool[] eBool = new bool[3];
        static void Main(string[] args)
        {
            Intro();
        }
        static void Intro()
        {
                Console.WriteLine("스파르타 마을에 오신 여러분 환영합니다.\n이 곳에서 던전으로 들어가기 전 행동을 할수있습니다.");
                Console.WriteLine("\n1. 상태 보기\n2. 인벤토리");
                Console.WriteLine("\n원하시는 행동을 입력해주세요");
                Console.Write(">>");

                int ActNum;
                if (int.TryParse(Console.ReadLine(), out ActNum))
                {
                    switch (ActNum)
                    {
                        case 1:
                            Console.Clear();
                            Pi();
                            break;
                        case 2:
                            Console.Clear();
                            Item();
                            break;
                        default:
                            Console.Clear();
                            Console.WriteLine("잘못된 입력입니다");
                            Intro();
                            break;
                    }
                }
                else
                {
                Console.Clear();
                Console.WriteLine("잘못된 입력입니다");
                Intro();
                }
        }
        static void Pi() //플레리어 상태확인
        {
            Console.WriteLine("상태 보기\n캐릭터의 정보가 표시됩니다");
            Console.WriteLine($"\n Lv.{player.level}\n{player.name}({player.job})\n공격력: {player.atk}\n방어력: {player.def}\n체력: {player.hp}\nGold: {player.gold}G");
            Console.WriteLine("\n 0. 나가기");
            Console.WriteLine("\n원하시는 행동을 입력해주세요");
            Console.Write(">>");
            int act2;
            if (int.TryParse(Console.ReadLine(), out act2))
            {
                switch (act2)
                {
                    case 0:
                        Console.Clear();
                        Intro();
                        break;
                    default:
                        Console.Clear();
                        Console.WriteLine("잘못된 입력입니다");
                        Pi();
                        break;
                }
            }
            else
            {
                Console.Clear();
                Console.WriteLine("잘못된 입력입니다");
                Pi();
            }

            
        }
        static void Item() //인벤토리 확인
        {
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"- {i+1} {items.item[i]} | {items.type2[items.type[i]]} + {items.abil[i]} | {items.ItemInfo[i]}");
            }

            Console.WriteLine("\n1.장착관리 \n0. 나가기");
            Console.WriteLine("\n원하시는 행동을 입력해주세요");
            Console.Write(">>");

            int act3;
            if (int.TryParse(Console.ReadLine(), out act3))
            {
                switch (act3)
                {
                    case 0:
                        Console.Clear();
                        Intro();
                        break;
                    case 1:
                        Console.Clear();
                        Inven();
                        break;
                    default:
                        Console.Clear();
                        Console.WriteLine("잘못된 입력입니다");
                        Item();
                        break;
                }
            }
            else
            {
                Console.Clear();
                Console.WriteLine("잘못된 입력입니다");
                Item();
            }

        }
        static void Inven()
        {
            Console.WriteLine("아이템 목록 - 장착 관리\n보유 중인 아이템을 관리할 수 있습니다.\n");
            for (int i = 0; i < 3; i++)
            {
                string e;
                if (eBool[i]==true)
                {
                    e = "[E]";
                }
                else { e = " "; }

                Console.WriteLine($"- {i + 1} {e} {items.item[i]} | {items.type2[items.type[i]]} + {items.abil[i]} | {items.ItemInfo[i]}");
            }

            Console.WriteLine("\n0. 나가기");
            Console.WriteLine("\n원하시는 행동을 입력해주세요");
            Console.Write(">>");

            int act3;
            if (int.TryParse(Console.ReadLine(), out act3))
            {
                switch (act3)
                {
                    case 0:
                        Console.Clear();
                        Item();
                        break;
                    case 1: // 갑옷 입기
                        Console.Clear();
                        eBool[0] = !eBool[0];
                        Inven();
                        break;
                    case 2: // 검 착용
                        Console.Clear();
                        eBool[1] = !eBool[1];
                        Inven();
                        break;
                    case 3: // 창 착용
                        Console.Clear();
                        eBool[2] = !eBool[2];
                        Inven();
                        break;
                    default:
                        Console.Clear();
                        Console.WriteLine("잘못된 입력입니다");
                        Inven();
                        break;
                }
            }
            else
            {
                Console.Clear();
                Console.WriteLine("잘못된 입력입니다");
                Inven();
            }
        }
    }
}
