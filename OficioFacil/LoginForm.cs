using System;
using System.Drawing;
using System.Windows.Forms;
using Firebase.Auth;
using Firebase.Auth.Providers; // Mantenha esta linha para EmailAuthProvider
using MaterialSkin;
using MaterialSkin.Controls; // Adicione esta linha


namespace OficioFacil
{
    public partial class LoginForm : MaterialForm
    {
        // SUA API KEY DO FIREBASE - SUBSTITUA SOMENTE ESTE VALOR
        // Você já me forneceu: AIzaSyB7CfJ10XNBi-CglxgmpDDvOlOZVCPh9Dw
        private const string FirebaseApiKey = "AIzaSyB7CfJ10XNBi-CglxgmpDDvOlOZVCPh9Dw";

        private FirebaseAuthClient authClient;

        public LoginForm()
        {
            InitializeComponent();

            authClient = new FirebaseAuthClient(new FirebaseAuthConfig
            {
                ApiKey = FirebaseApiKey,
                AuthDomain = "oficiofacilauth.firebaseapp.com",
                Providers = new[]
                {
                    new EmailProvider()    // <-- esta linha ativa email/senha
                }
            });

            lblMensagemErro.ForeColor = Color.Red;
            lblMensagemErro.Text = string.Empty;
        }


        private async void btnLogin_Click(object sender, EventArgs e)
        {
            lblMensagemErro.Text = string.Empty;
            btnLogin.Enabled = false;

            string email = txtEmail.Text.Trim();
            string senha = txtSenha.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(senha))
            {
                lblMensagemErro.Text = "Por favor, preencha E-mail e Senha.";
                btnLogin.Enabled = true;
                return;
            }

            try
            {
                UserCredential userCredential = await authClient.SignInWithEmailAndPasswordAsync(email, senha);

                MessageBox.Show($"Login bem-sucedido! Bem-vindo, {userCredential.User.Info.Email}.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Form1 mainForm = new Form1();
                this.Hide();
                mainForm.ShowDialog();
                this.Close();

            }
            catch (FirebaseAuthException ex)
            {
                // --- CORREÇÃO AQUI: Melhora do tratamento da mensagem de erro ---
                string userFriendlyMessage = "Ocorreu um erro no login. Por favor, verifique suas credenciais.";

                switch (ex.Reason)
                {
                    case AuthErrorReason.InvalidEmailAddress:
                    case AuthErrorReason.WrongPassword: // Este é o caso que você está vendo na imagem
                    case AuthErrorReason.UserNotFound:
                        //case AuthErrorReason.InvalidCredentials: // Para abranger casos onde a combinação não é válida
                        userFriendlyMessage = "E-mail ou senha incorretos. Por favor, tente novamente.";
                        break;
                    case AuthErrorReason.TooManyAttemptsTryLater:
                        userFriendlyMessage = "Muitas tentativas falhas. Por favor, aguarde e tente novamente mais tarde.";
                        break;
                    case AuthErrorReason.MissingPassword:
                        userFriendlyMessage = "A senha não foi fornecida.";
                        break;
                    case AuthErrorReason.EmailExists: // Caso de registro, não de login, mas bom ter
                        userFriendlyMessage = "Este e-mail já está em uso.";
                        break;
                    //case AuthErrorReason.NetworkRequestFailed:
                    //    userFriendlyMessage = "Erro de conexão. Verifique sua internet e tente novamente.";
                    //    break;
                    // Você pode adicionar mais casos se encontrar outros erros específicos que deseja tratar.
                    // Por exemplo: AuthErrorReason.UserDisabled, AuthErrorReason.OperationNotAllowed, etc.
                    default:
                        // Para qualquer outro erro não tratado especificamente, exibe uma mensagem genérica
                        // O log ex.Message pode ser útil para depuração, mas não para o usuário final.
                        // Debug.WriteLine($"Erro Firebase não tratado: {ex.Reason} - {ex.Message}"); 
                        break;
                }
                lblMensagemErro.Text = userFriendlyMessage;
            }
            catch (Exception ex)
            {
                // Para erros que não são FirebaseAuthException (ex: erro de rede mais geral, etc.)
                lblMensagemErro.Text = "Ocorreu um erro inesperado. Por favor, tente novamente.";
                // Opcional: Debug.WriteLine($"Erro inesperado geral: {ex.Message}");
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }

        private void txtSenha_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin_Click(sender, e);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}