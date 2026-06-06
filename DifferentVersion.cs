using System.CodeDom.Compiler;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace ConsoleApp5
{
    internal class Program
    {

        static void Main(string[] args)
        {
            Liste tyList = new Liste();
            int secim = menu();
            
            while (secim != 8)
            {
                switch (secim)
                {
                    case 1:
                        {

                            Console.WriteLine("Başa eklemek istediğiniz sayı = ");
                            int s1 = Convert.ToInt32(Console.ReadLine());
                            tyList.basaEkle(s1);
                            Console.Clear();
                            Console.WriteLine("Başa değer eklendi");
                            break;
                        }
                    case 2:
                        {
                            Console.WriteLine("Sona eklemek istediğiniz sayı = ");
                            int s1 = Convert.ToInt32(Console.ReadLine());
                            tyList.sonaEkle(s1);
                            Console.Clear();
                            Console.WriteLine("Sona değer eklendi.");
                            break;
                        }
                    case 3:
                        {
                            tyList.bastanSil();
                            Console.Clear();
                            Console.WriteLine("Baştan değer silindi.");
                            break;
                        }
                    case 4:
                        {
                            tyList.sondanSil();
                            Console.WriteLine("Sondaki değer silindi");
                            Console.Clear();
                            break;
                        }
                    case 5:
                        {
                            tyList.yazdir();
                            Console.Clear();
                            break;
                        }
                    case 6:
                        {
                            Console.Write("Kaçıncı indise ekleyelim ?");
                            int s1 = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("");
                            Console.Write("Hangi değeri ekleyelim");
                            int s2 = Convert.ToInt32(Console.ReadLine());
                            tyList.arayaEkle(s1,s2);
                            Console.WriteLine("Düğüm" + s1 + ".ci indise eklendi. Değeri " + s2);
                            Console.Clear();
                            break;
                        }
                    case 7: 
                        {
                            Console.Write("Kaçıncı indisteki değeri silmek istiyorsunuz?");
                            int s1 = Convert.ToInt32(Console.ReadLine());
                            tyList.aradanSilme(s1);
                            Console.Clear();
                            break;
                        }
                    case 8:
                        {
                            break;
                        }
                    case 9: 
                        {
                            tyList.ElemanSayisi();
                            break;
                        }    
                    default:
                        {
                            Console.Clear();
                            Console.WriteLine("Hatalı seçim yaptınız.");
                            break;
                        }


                }
                
                tyList.yazdir();
                secim = menu();
            }

        }
        public static int menu()
        {
            Console.WriteLine("Hoşgeldiniz ! ");
            int secim;
            Console.WriteLine("1.Başa Ekle");
            Console.WriteLine("2.Sona Ekle");
            Console.WriteLine("3.Baştan Sil");
            Console.WriteLine("4.Sondan sil");
            Console.WriteLine("5.Oluşturduğun düğümü yazdır.");
            Console.WriteLine("6.araya ekle");
            Console.WriteLine("7.aradan silme.");
            Console.WriteLine("8.menüden çıkış.");
            Console.WriteLine("9.eleman sayısı");
            Console.WriteLine("Seçiminiz = " ); secim = Convert.ToInt32(Console.ReadLine());
            return secim;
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
            public Node head;
            public Liste()
            {
                head = null;
                
            }
            public void basaEkle(int data)
            {
                Node eleman = new Node(data);
                if (head == null)
                {
                    Console.WriteLine("İlk düğüm oluşturuldu.");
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
                if(head == null)
                {
                    Console.WriteLine("Düğüm oluşturuldu, ilk düğüm eklendi.");
                    head = eleman;
                }
                else
                {
                    Node temp = head;
                    while (temp.next != null)
                    {
                        temp = temp.next;   
                    }
                    Console.WriteLine("Sona düğüm eklendi.");
                    temp.next = eleman;
                    
                }
            }
            public void bastanSil()
            {
                if (head == null)
                {
                    Console.WriteLine("Düğüm yok");
                }
                else
                {
                    head = head.next;

                }
            }
            public void sondanSil()
            {
                if (head == null)
                {
                    Console.WriteLine("Liste boş");
                }
                else if (head.next == null)
                {
                    Console.WriteLine("Listedeki olan son eleman silindi.");
                    head = null;
                }
                else
                {
                    Node temp = head;
                    Node temp2 = temp;
                    while (temp.next!= null)
                    {
                        temp2 = temp;
                        temp = temp.next;
                    }
                    Console.WriteLine("Sondaki eleman silindi.");
                    temp2.next = null;
                }
            }
            public void yazdir()
            {
                Node temp = head;
                if (head == null)
                {
                    Console.WriteLine("Liste boş");
                }
                else
                {
                    Console.Write("Baş -> ");
                    while (temp.next != null)
                    {
                        Console.Write(temp.data + " -> ");
                        temp = temp.next;
                    }
                    Console.Write(temp.data +  " son ");
                }
            }
            public void arayaEkle(int indis , int data)
            {
                bool sonuc = false;
                Node eleman = new Node(data);
                if (head == null && indis == 0)
                {
                    sonuc = true;
                    head = eleman;
                }
                else if (indis == 0)
                {
                    sonuc = true;
                    basaEkle(data);
                    

                }
                else
                {
                    sonuc = true;
                    Node temp = head;
                    Node temp2 = temp;
                    int i = 0;
                    while (temp.next != null)
                    {
                        if (i == indis)
                        {
                            temp2.next = eleman;
                            eleman.next = temp;
                            i++;
                            break;
                        }
                        temp2 = temp;
                        temp = temp.next;
                        i++;
                    }
                    if (i == indis)
                    {
                        temp2.next = eleman;
                        eleman.next = temp;
                        Console.WriteLine("Araya eklendi.");
                    }
                   
                }
                
            }
            public void aradanSilme(int indis)
            {
                bool sonuc = false;
                if (head == null)
                {
                    sonuc = true;
                    Console.WriteLine("Silinecek düğüm yok");
                }
                else if (head.next==null && indis == 0)
                {
                    sonuc = true;
                    head = null;
                    Console.WriteLine("Listede olan son eleman da silindi.");
                }
                else if (head.next!=null && indis==0)
                {
                    bastanSil();
                }
                else
                {
                    sonuc = true;
                    Node temp = head;
                    Node temp2 = temp;
                    int i = 0;
                    while (temp.next != null)
                    {
                        
                        if (i == indis)
                        {
                            temp2.next = temp.next;
                            i++;
                            break;
                        }
                        temp2 = temp;
                        temp = temp.next;
                        i++;
                    }

                    if (i == indis)
                    {
                        temp2.next = null;
                        i++;

                    }
                }
                if(sonuc == false)
                {
                    Console.WriteLine("Hatalı");
                }
            }
            public void ElemanSayisi()
            {
                int sayac = 0;
                Node temp = head;
                while (temp.next != null)
                {
                    temp = temp.next;
                    sayac++;
                }
                sayac++;
                Console.WriteLine("Toplam eleman sayısı  " + sayac);
            }

            

            
            
        }

    }
}
