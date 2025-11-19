using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab_9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public class Cat
        {
            public string Name { get; set; }        
            public string Color { get; set; }       
            public int Age { get; set; }           
            public string Mood { get; set; }        

           
            public Cat(string name, string color, int age, string mood)
            {
                Name = name;
                Color = color;
                Age = age;
                Mood = mood;
            }

            
            public override string ToString()
            {
                return $" {Name} - {Color}, {Age} років, mood: {Mood}";
            }

           
            public string GetDescription()
            {
                return $"{Name} - це {Color} котик віком {Age} років. Зараз {Name} {Mood} ";
            }
        }

        
        public class CatShelter
        {
            private Cat[] cats;                    
            public int TotalCats { get; private set; }   
            public int Capacity { get; private set; }    

           
            public CatShelter(int size)
            {
                cats = new Cat[size];
                Capacity = size;
                TotalCats = 0;
            }

           
            public Cat this[int index]
            {
                get 
                {
                   
                    if (index < 0 || index >= Capacity)
                    {
                        return null; 
                    }
                    return cats[index]; 
                }
                set
                {
                    
                    if (index >= 0 && index < Capacity)
                    {
                        cats[index] = value; 
                        UpdateCatCount(); 
                    }
                }
            }

            
            private void UpdateCatCount()
            {
           
                int count = 0;
                for (int i = 0; i < Capacity; i++)
                {
                    if (cats[i] != null)
                    {
                        count++;
                    }
                }
                TotalCats = count;
            }

           
            public string GetAllCats()
            {
                string result = $"Притулок для котиків\n";
                result += $"Заповнено: {TotalCats} з {Capacity} місць\n\n";

                for (int i = 0; i < Capacity; i++)
                {
                    if (cats[i] != null)
                    {
                        result += $"Клітка {i}: {cats[i].ToString()}\n";
                    }
                    else
                    {
                        result += $"Клітка {i}: [порожня] \n";
                    }
                }

                return result;
            }

            
            public string GetDetailedInfo()
            {
                string result = "Детальна інформація:\n\n";

                for (int i = 0; i < Capacity; i++)
                {
                    if (cats[i] != null)
                    {
                        result += $"{i + 1}. {cats[i].GetDescription()}\n\n";
                    }
                }

                return result;
            }

            
            public Cat FindCatByName(string name)
            {
               
                for (int i = 0; i < Capacity; i++)
                {
                    if (cats[i] != null && cats[i].Name == name)
                    {
                        return cats[i]; 
                    }
                }
                return null; 
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            CatShelter shelter = new CatShelter(6);

            string log = "Заселення у притулок\n\n";

           
            shelter[0] = new Cat("Мурчик", "рудий", 2, "спить");
            log += " Мурчик заселений у клітку 0\n";

            shelter[1] = new Cat("Барсик", "чорний", 3, "грає");
            log += "Барсик заселений у клітку 1\n";

            shelter[2] = new Cat("Пухнастик", "білий", 1, "їсть");
            log += " Пухнастик заселений у клітку 2\n";

            shelter[3] = new Cat("Сірко", "сірий", 5, "муркоче");
            log += " Сірко заселений у клітку 3\n";

            shelter[4] = new Cat("Рижик", "рудий", 4, "дивиться у вікно");
            log += "Рижик заселений у клітку 4\n";

         

            log += "\nСтатистика-\n";
            log += $"Усього котиків у притулку: {shelter.TotalCats} \n";
            log += "Є одне вільне місце! \n";

            
            label1.Text = log;

            
            label1.Text = shelter.GetAllCats();
            label1.Text += "\n" + shelter.GetDetailedInfo();

           
            Cat myCat = shelter[2]; 
            
            if (myCat != null)
            {
                label1.Text += $"З клітки 2: {myCat.ToString()}\n";
            }
            else
            {
                label1.Text += "Клітка порожня\n";
            }

           
            Cat foundCat = shelter.FindCatByName("Барсик");
            label1.Text += "\nПошук по імені\n";
            if (foundCat != null)
            {
                label1.Text += $"Знайдено котика: {foundCat.ToString()}";
            }
            else
            {
                label1.Text += "Котика не знайдено";
            }

        }

    }
}

