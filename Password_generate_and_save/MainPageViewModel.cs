using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using System.Windows.Input;
//using AuthenticationServices;


namespace Password_generate_and_save
{
    internal class MainPageViewModel : INotifyPropertyChanged
    {
        //eventによる制限により、外部からはこのリストへの関数の追加・解除以外はアクセスできず、追加された関数の実行は所持クラス（MainPageViewModel）のみ行える
        public event PropertyChangedEventHandler? PropertyChanged; //PropertyChangedEventHandlerはデリゲートという型で、「誰が(Sender)」「どのプロパティ(e)を」変更したかを受け取る関数ポインタのみリスト登録できる
        //デリゲート自体は「特定の引数と戻り値を持つ、関数ポインタの型」である

        //protectedは継承先（子）と、このクラス内のみで使えるようにする
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")　//[]はAttribute(属性)といい、CallerMemberNameは呼び出し元の名前を指定する
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName)); //this(Sender)は発信元（今回はMainPageViewModel）を示す
            //Invokeはリスト登録された関数の一斉実行命令を意味する
        }

        public ObservableCollection<PasscodeItem> Passcodes { get; set; } = new ();

        private const string StorageKey = "my_secret_data";

        private string _currentPasscode = "---";
        public string CurrentPasscode
        {
            get => _currentPasscode; //_currentPasscodeの値を読み取り
            set { _currentPasscode=value; OnPropertyChanged(); } //_currentPasscodeを外から受け取ったvalueで受け取り　更にOnPropertyChangedで画面更新
        }

        private int _passcodeLength = 6;
        public int PasscodeLength
        {
            get => _passcodeLength;
            set { _passcodeLength=value; OnPropertyChanged(); }
        }

        private bool useNumbers = true;
        public bool UseNumbers
        {
            get => useNumbers;
            set { useNumbers = value; OnPropertyChanged(); }
        }

        private bool useUppercase = true;
        public bool UseUppercase
        {
            get => useUppercase;
            set { useUppercase = value; OnPropertyChanged(); }
        }

        private bool useLowercase = true;
        public bool UseLowercase
        {
            get => useLowercase;
            set { useLowercase = value; OnPropertyChanged(); }
        }

        private bool useSymbols = true;
        public bool UseSymbols
        {
            get => useSymbols;
            set { useSymbols = value; OnPropertyChanged(); }
        }

        private string _memoInput = "";
        public string MemoInput
        {
            get => _memoInput;
            set { _memoInput = value; OnPropertyChanged(); }
        }

        // ICommandはインターフェース　Viewのボタンと関数を結びつける役割を持つ
        /*数字パスワード生成と文字パスワード生成と記号入りごちゃまぜパスワード生成のコマンドを定義してた部分　全部入り一括生成コマンドが使えなくなったらコメントアウトを外してね*/
        /*
        public ICommand GenerateNumericCommand { get; }
        public ICommand GenerateComplexCommand { get; }
        public ICommand GenerateWithSymbolCommand { get; }
        */

        public ICommand GenerateCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand LoadCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ToggleVisibilityCommand { get; }
        
        /*
        private void GenerateNumeric()
        {
            CurrentPasscode = PasscodeGenerator.GenerateNumericPasscode(PasscodeLength);
        }

        private void GenerateComplex()
        {
            CurrentPasscode = PasscodeGenerator.GenerateAlphanumericPasscode(PasscodeLength);
        }

        private void GenerateWithSymbol()
        {
            CurrentPasscode = PasscodeGenerator.GeneratePasscodeWithSynbols(PasscodeLength);
        }
        */

        private void GeneratePasscode()
        {
            CurrentPasscode = PasscodeGenerator.GenerateCustomPasscode(
                PasscodeLength,
                UseNumbers,
                UseLowercase,
                UseUppercase,
                UseSymbols
                );
        }

        private async void SavePasscode()
        {
            if (CurrentPasscode == "---") return;
            Passcodes.Add(new PasscodeItem { Passcode = CurrentPasscode, Memo = MemoInput });
            await SecureStorageManager.SaveAsync(StorageKey, Passcodes.ToList());
            MemoInput = "";
            await App.Current.MainPage.DisplayAlert("保存完了", "リストに追加しました", "OK");
        }

        private async void LoadData()
        {
            var loadedList = await SecureStorageManager.LoadAsync<List<PasscodeItem>>(StorageKey);
            if (loadedList != null)
            {
                Passcodes.Clear();
                foreach (var item in loadedList)
                {
                    Passcodes.Add(item);
                }
            }
        }

        private async void DeletePasscode(PasscodeItem itemToDelete)
        {
            if (itemToDelete == null) return;

            bool isYes = await App.Current.MainPage.DisplayAlert("確認", $"{itemToDelete.Memo} を削除しますか？", "はい", "いいえ");
            if (isYes)
            {
                Passcodes.Remove(itemToDelete);
                await SecureStorageManager.SaveAsync(StorageKey, Passcodes.ToList());
            }
        }

        private void ToggleVisibility(PasscodeItem item)
        {
            if (item != null)
            {
                item.IsVisible = !item.IsVisible;
            }
        }

        public MainPageViewModel()
        {
            /*
            GenerateNumericCommand = new Command(GenerateNumeric);
            GenerateComplexCommand = new Command(GenerateComplex);
            GenerateWithSymbolCommand = new Command(GenerateWithSymbol);
            */
            GenerateCommand = new Command(GeneratePasscode);
            SaveCommand = new Command(SavePasscode);
            LoadCommand = new Command(LoadData);
            DeleteCommand = new Command<PasscodeItem>(DeletePasscode);
            ToggleVisibilityCommand = new Command<PasscodeItem>(ToggleVisibility);

            //起動時に保存したパスワードリストを読み込み
            LoadData();
        }
    }
}
