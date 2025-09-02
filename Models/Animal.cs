using System.ComponentModel.DataAnnotations;

namespace ZooCRUD.Controllers
{
    public class Animal
    {

        [Required(ErrorMessage ="Введите имя для животного ")]
        public string Name { get; set; }
        public int Energy { get; set; }
        //{
        //    //get { return Energy; }
        //    //set { value += Energy;if (Energy > 100) Energy = 100;  }

        //}
        [MinLength(10,ErrorMessage ="Вы должны дать описание животному")]
        public string Description { get; set; }

    }
}
