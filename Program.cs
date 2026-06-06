using System.ComponentModel.Design;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Liste tylist = new Liste();
            int secim = menu();
            while (secim != 7)
            {
                switch (secim)
                {
                    case 1:
                        {
                            Console.Write("Eklenecek sayıyı giriniz = ");
                            int s1 = Convert.ToInt32(Console.ReadLine());
                            tylist.basaEkle(s1);
                            Console.Clear();
                            Console.WriteLine("Eklendi.");
                            tylist.bastanYazdir();
                            break;
                        }
                    case 2:
                        {
                            Console.Write("Eklenecek sayıyı giriniz.");
                            int s1 = Convert.ToInt32(Console.ReadLine());
                            tylist.sonaEkle(s1);
                            Console.Clear();
                            Console.WriteLine("Eklendi.");
                            tylist.bastanYazdir();
                            break;
                        }
                    case 3:
                        {
                            tylist.bastanSil();
                            Console.Clear();
                            Console.WriteLine("Silindi");
                            tylist.bastanYazdir();
                            break;
                        } 
                    case 4:
                        {
                            tylist.sondanSil();
                            Console.Clear();
                            Console.WriteLine("Sondan silindi");
                            tylist.bastanYazdir();
                            break;
                        }
                    case 5:
                        {
                            Console.Write("İndis giriniz.");
                            int indis1 = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("İstediğiniz değeri giriniz.");
                            int deger = Convert.ToInt32(Console.ReadLine());
                            tylist.arayaEkle(indis1, deger);
                            Console.Clear();
                            tylist.bastanYazdir();
                            break;
                        }
                    case 6:
                        {
                            Console.Write("İndis giriniz.");
                            int indis1 = Convert.ToInt32(Console.ReadLine());
                            tylist.aradanSil(indis1);
                            Console.Clear();
                            tylist.bastanYazdir();
                            break;
                        }
                    case 7:
                        {
                            break;
                        }
                }
                secim = menu();
            }
        }

        public static int menu()
        {
            Console.WriteLine("1.Başa ekle");
            Console.WriteLine("2.Sona ekle");
            Console.WriteLine("3.Baştan sil");
            Console.WriteLine("4.Sondan sil");
            Console.WriteLine("5.Araya ekle.");
            Console.WriteLine("6.Aradan sil.");
            int secim = Convert.ToInt32(Console.ReadLine());
            return secim;
        }
    }
    public class Node
    {
        public int data;
        public Node next;
        public Node(int data)
        {
            this.data = data;
            next = null;
        }
    }
    public class Liste
    {
        Node head;
        public Liste()
        {
            head = null;
        }
        public void basaEkle(int data)
        {
            Node eleman = new Node(data);
            if (head  == null)
            {
                head = eleman;
            }
            else
            {
                eleman.next = head;
                head = eleman;
            }
        }
        public void sonaEkle(int data)
        {
            Node eleman = new Node(data);
            Node temp = head;
            if(head == null)
            {
                head = eleman;
            }
            else
            {
                while (temp.next != null)
                {
                    temp = temp.next;
                }
                temp.next = eleman;
            }
        }
        public void bastanSil()
        {
            if(head == null)
            {
                Console.WriteLine("Liste boş");
                return;
            }
            else
            {
                head = head.next;
            }
        }
        public void sondanSil()
        {
            Node temp = head;
            Node temp2 = temp;
            if (head == null)
            {
                Console.WriteLine("Liste boş");
                return;
            }
            else
            {
                while (temp.next != null)
                {
                    temp2 = temp;
                    temp = temp.next;
                }
                temp2.next = null;

            }
        }
        public void bastanYazdir()
        {
            Node temp= head;
            Console.Write("Baş ->");
            while (temp.next!= null)
            {
                Console.Write(temp.data + "->");
                temp = temp.next;
                
            }
            Console.WriteLine(temp.data + "SON");

        }
        public void arayaEkle (int indis , int data)
        {
            int i = 0;
            Node eleman = new Node(data);
            if (head == null && indis == 0) 
            {
                head = eleman;
            }
            else if (head.next == null && indis == 0)
            {
                eleman.next = head;
                head = eleman;
            }
            else if (head.next != null && indis == 0)
            {
                eleman.next = head;
                head = eleman;
            }
            else
            {
                Node temp = head;
                Node temp2 = temp;
                while (temp.next != null)
                {
                    if (indis == i)
                    {
                        temp2.next = eleman;
                        eleman.next = temp;
                        i++;
                    }
                    i++;
                    temp2 = temp;
                    temp = temp.next;

                }
                if (indis == i)
                {
                    sonaEkle(data);
                }
            }
        }
        public void aradanSil(int indis)
        {
            int i = 0;
            Node temp = head;
            Node temp2 = temp;
            if (head==null && indis == 0)
            {
                Console.WriteLine("Liste boş");
                return;
            }
            else if (head.next != null && indis == 0)
            {
                head = head.next;
            }
            else
            {
                while (temp.next != null )
                {
                    if(indis == i)
                    {
                        temp2.next = temp.next;
                        i++;
                    }
                    i++;
                    temp2 = temp;
                    temp = temp.next;
                }
                if (indis == i)
                {
                    sondanSil();
                }
            }
        }
    }
}
