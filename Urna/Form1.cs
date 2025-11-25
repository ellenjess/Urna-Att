using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;

namespace Urna
{
    public partial class Form1 : Form
    {
        // Lista fixa de candidatos
        private List<Candidato> candidatos = new List<Candidato>()
        {
            new Candidato { Numero = "1", Nome = "João", Partido = "XYZ", Foto = "Imagens/joao.jpg" },
            new Candidato { Numero = "2", Nome = "Maria", Partido = "ABC", Foto = "Imagens/maria.jpg" }
        };

        public Form1()
        {
            InitializeComponent();
            MostrarCandidatosNaTela();
        }

        // Mostra a lista no painel superior
        private void MostrarCandidatosNaTela()
        {
            string txt = "CANDIDATOS REGISTRADOS:\n\n";

            foreach (var c in candidatos)
                txt += $"{c.Numero} - {c.Nome} ({c.Partido})\n";

            lblCandidatos.Text = txt;
        }

        // Atualiza o preview ao digitar
        private void AtualizarPreview()
        {
            string numero = txtNumero.Text.Trim();
            var cand = candidatos.FirstOrDefault(c => c.Numero == numero);

            if (cand == null)
            {
                picFoto.Image = null;
                lblNomePreview.Text = "";
                lblNumeroPreview.Text = "";
                lblPartidoPreview.Text = "";
                return;
            }

            lblNomePreview.Text = "Nome: " + cand.Nome;
            lblNumeroPreview.Text = "Número: " + cand.Numero;
            lblPartidoPreview.Text = "Partido: " + cand.Partido;

            if (File.Exists(cand.Foto))
            {
                picFoto.Image = Image.FromFile(cand.Foto);
            }
            else
            {
                picFoto.Image = null;
            }
        }

        // Evento dos botões numéricos
        private void Numero_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtNumero.Text += btn.Text;

            AtualizarPreview();
        }

        // CONFIRMA
        private void btnConfirma_Click(object sender, EventArgs e)
        {
            string voto = txtNumero.Text.Trim();
            var candidato = candidatos.FirstOrDefault(c => c.Numero == voto);

            if (candidato != null)
            {
                candidato.Votos++;
                lblMensagem.Text = $"Voto computado: {candidato.Nome}";
                File.AppendAllText("votos.txt", $"{candidato.Numero};{candidato.Nome}{Environment.NewLine}");
            }
            else if (voto == "")
            {
                lblMensagem.Text = "Voto em Branco!";
                File.AppendAllText("votos.txt", "BRANCO" + Environment.NewLine);
            }
            else
            {
                lblMensagem.Text = "Voto Nulo!";
                File.AppendAllText("votos.txt", "NULO" + Environment.NewLine);
            }

            txtNumero.Clear();
            AtualizarPreview();
        }

        // CORRIGE
        private void btnCorrige_Click(object sender, EventArgs e)
        {
            txtNumero.Clear();
            lblMensagem.Text = "";
            AtualizarPreview();
        }

        // BRANCO
        private void btnBranco_Click(object sender, EventArgs e)
        {
            txtNumero.Clear();
            lblMensagem.Text = "Voto Branco!";
            File.AppendAllText("votos.txt", "BRANCO" + Environment.NewLine);

            AtualizarPreview();
        }

        // RESULTADO
        private void btnResultado_Click(object sender, EventArgs e)
        {
            string resultado = "RESULTADO FINAL:\n\n";

            foreach (var c in candidatos)
                resultado += $"{c.Numero} - {c.Nome}: {c.Votos} voto(s)\n";

            int brancos = 0, nulos = 0;

            if (File.Exists("votos.txt"))
            {
                var linhas = File.ReadAllLines("votos.txt");
                brancos = linhas.Count(l => l == "BRANCO");
                nulos = linhas.Count(l => l == "NULO");
            }

            resultado += $"\nBrancos: {brancos}\nNulos: {nulos}";

            MessageBox.Show(resultado, "Apuração");
        }
    }
}
