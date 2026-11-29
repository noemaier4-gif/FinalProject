namespace ViewModels;

public class ClassifyViewModel : BaseViewModel
{
    public ClassifyViewModel()
    {
        Title = "זיהוי תמונה";
        Description = "המסך הראשי. המשתמש מצלם או בוחר תמונה מהגלריה, והאפליקציה מציגה את שלוש התשובות של המודל עם אחוז הביטחון. בסוף המשתמש מסמן אם הזיהוי נכון.";
    }
}
