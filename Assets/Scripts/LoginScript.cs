using Mono.Data.Sqlite;
using System.Data;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SQLite4Unity3d;
public class User
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Password { get; set; }
    public int IdInv { get; set; }
}

public class LoginScript : MonoBehaviour
{
    [Header("Cosas UI")]
    [SerializeField] private CanvasGroup _warningGroup;
    [SerializeField] private TMP_Text _titleText;
    [SerializeField] private Button _actionButton;
    [SerializeField] private Button _changeModeButton;

    private string _usernameInp;
    private string _passwordInp;

    private SQLiteConnection _database;

    void Start()
    {
        ChangeMode(true);

        _database = new SQLiteConnection(Application.dataPath + "/Database.db");
        _database.CreateTable<User>();

    }

    void OnDestroy()
    {
        _database.Close();
    }

    public void UsernameInpChanged(string username)
    {
        _usernameInp = username;
    }

    public void PasswordInpChanged(string password)
    {
        _passwordInp = password;
    }

    #region Old Version
    /*public void CheckLogin()
    {
        string warningText = "";
        int idInv = 1;
        bool isLoginCorrect = DatabaseConnection.Instance.CheckLogin(usernameInp, passwordInp, out idInv, out warningText);

        if (isLoginCorrect)
        {
            UserData.Instance.Username = usernameInp;
            UserData.Instance.Password = passwordInp;
            UserData.Instance.IdInv = idInv;

            SceneManager.LoadScene(1);
        }
        else
        {
            ShowWarning(warningText);
        }
    }

    private void RegisterUser()
    {
        bool existingUser = DatabaseConnection.Instance.UserExists(usernameInp);

        IDbCommand dbCommandReadValues = dbConnection.CreateCommand();
        dbCommandReadValues.CommandText = "SELECT Username, Password FROM Users";

        IDataReader dataReader = dbCommandReadValues.ExecuteReader();

        while (dataReader.Read())
        {
            string username = dataReader.GetString(0);

            if (usernameInp == username)
            {
                existingUser = true;
                break;
            }
        }

        dataReader.Close();

        if (!existingUser)
        {
            DatabaseConnection.Instance.CreateUser(usernameInp, passwordInp);

            ShowWarning($"Registration successful");
        }
        else
        {
            ShowWarning($"User with the name {usernameInp} exists");
        }
    }

    public void OnInputFieldChanged()
    {
        actionButton.interactable = ((usernameInp.Length > 0) && (passwordInp.Length > 7));
    }*/
    #endregion

    public void RegisterUser()
    {
        var users = _database.Table<User>();

        foreach(var user in users)
        {
            if(user.Nombre == _usernameInp)
            {
                ShowWarning("User with that username exists");
                return;
            }
        }

        User userToCreate = new User { Nombre = _usernameInp, Password = _passwordInp };
        _database.Insert(userToCreate);
        ShowWarning("User registered correctly");

    }

    public void Login()
    {
        var users = _database.Table<User>();

        bool userExists = false;
        bool passwordCorrect = false;
        int idInv = 0;

        foreach (var user in users)
        {
            if(user.Nombre == _usernameInp)
            {
                userExists = true;
                if(user.Password == _passwordInp)
                {
                    passwordCorrect = true;
                    idInv = user.IdInv;
                }
            }
        }

        if(userExists && !passwordCorrect)
        {
            ShowWarning("Incorrect password");
            return;
        }
        else if(userExists && passwordCorrect)
        {
            UserData.Instance.Username = _usernameInp;
            UserData.Instance.Password = _passwordInp;
            UserData.Instance.IdInv = idInv;

            SceneManager.LoadScene(1);
        }
    }

    public void DeleteUser()
    {
        var users = _database.Table<User>();

        bool userCorrect = false;

        foreach (var user in users)
        {
            if (user.Nombre == _usernameInp)
            {
                userCorrect = true;

                if (user.Password == _passwordInp)
                {
                    _database.Delete(user);
                    ShowWarning("User deleted correctly");
                    return;
                }
            }
        }

        if (userCorrect)
        {
            ShowWarning("Introduce the correct password to delete the user");
        }
        else
        {
            ShowWarning("You cannot delete a user that does not exists");
        }
        
    }

    private void ShowWarning(string warningText)
    {
        _warningGroup.alpha = 1;
        _warningGroup.interactable = true;
        _warningGroup.blocksRaycasts = true;

        _warningGroup.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().SetText(warningText);
    }

    public void CloseWarning()
    {
        _warningGroup.alpha = 0;
        _warningGroup.interactable = false;
        _warningGroup.blocksRaycasts = false;
    }

    private void ChangeMode(bool login)
    {
        _actionButton.onClick.RemoveAllListeners();
        _changeModeButton.onClick.RemoveAllListeners();
        _changeModeButton.onClick.AddListener(delegate { ChangeMode(!login); });

        if (login)
        {
            _titleText.SetText("LOGIN");
            _actionButton.onClick.AddListener(delegate { Login(); });
        }
        else
        {
            _titleText.SetText("REGISTER");
            _actionButton.onClick.AddListener(delegate { RegisterUser(); });
        }

        _actionButton.GetComponentInChildren<TMP_Text>().SetText(login ? "Login" : "Register");
        _changeModeButton.GetComponentInChildren<TMP_Text>().SetText(login ? "Register" : "Login");
    }
}
