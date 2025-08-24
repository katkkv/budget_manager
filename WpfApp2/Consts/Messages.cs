namespace BudgetPlannerApp.Consts
{
    internal class Messages
    {
        //RegisterError
        public static string WrongLogin => "Неправильный логин, или пароль";
        public static string UserNameSpace => "Имя пользователя и пароль не могут начинаться с пробела.";
        public static string UserNameLength => "Имя пользователя не может быть более, чем 24 символа.";
        public static string UserAlreadyExit => "Пользователь с таким именем уже существует.";
        public static string UserNameValid => "Имя пользователя должно начинаться с буквы. Может сожержать буквы, цифры, символ _ и -.";
        public static string PasswordValid => "Пароль может состоять из цифр и букв. Длина пароля должны быть более 4 и менее 12 символов.";


        public static string TitleSpace => "Поле не может начинаться с пробела.";
        public static string ErrorDate => "Конечная дата не может быть раньше начальной.";
        public static string TitleText => "Название должно начинаться с буквы. Может сожержать буквы, цифры, символ _ и -.";
        public static string MissingInfo => "Поля, отмеченные *, должны быть заполнены.";
        public static string MissingField => "Поля не должны быть пустыми.";
        public static string NameLength => "Название не может содержать более, чем 24 символа.";
        public static string DescriptionLength => "Описание не может содержать более, чем 250 символа.";
        public static string InvalidName => "Название должно состоять только из символов русского и английского алфавита.";

        //BudgetError
        public static string LimitBudget => "Максимальное допустимое значение суммы 1000000000.";
        public static string NegativeBudget => "Сумма должна быть больше 0.";
        public static string InvalidBudgetFormat => "Поле бюджета может быть только числового формата (целого/десятичного), десятичная часть указывается через запятую.";
        public static string MissingBudget => "Вам нужно указать сумму бюджета!";

        //SomeMessage
        public static string NewListAdded => "Новая категория успешно добавлена!";
        public static string NewListItemAdded => "Новые расходы успешно добавлены!";
        public static string NewIncomeAdded => "Новые доходы успешно добавлены!";
        public static string ListRemove => "Категория будет удалена. Вы согласны?";
        public static string ChooseItem => "Пожалуйста, выберете элемент из списка!";
        public static string ItemRemoved => "Элемент удален.";
        public static string SomethingWrong => "Что-то пошло не так, попробуйте ещё раз";
    }
}