using System;
using System.Diagnostics;
using System.IO;
using System.Collections.Generic;

namespace OtimizadorWindows
{
    class Program
    {
        static void Main(string[] args)
        {
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
            Console.Title = "Otimizador do Windows";
            Console.WriteLine("========================================");
            Console.WriteLine("         OTIMIZADOR DO WINDOWS 1.4      ");
            Console.WriteLine("========================================\n");

            // ==========================================
            // ETAPA DE PERGUNTAS (Configuração Inicial)
            // ==========================================
            Console.WriteLine("Responda com 'S' para Sim ou qualquer outra tecla para Não.\n");

            Console.Write("Você quer limpar as pastas temporárias? (S/N): ");
            bool executarLimpeza = Console.ReadLine()?.Trim().ToUpper() == "S";

            Console.Write("Você quer deixar o computador no modo de alto desempenho? (S/N): ");
            bool executarEnergia = Console.ReadLine()?.Trim().ToUpper() == "S";

            Console.Write("Você quer rodar o DISM (Reparação da imagem)? (S/N): ");
            bool executarDism = Console.ReadLine()?.Trim().ToUpper() == "S";

            Console.Write("Você quer rodar o sfc /scannow para limpar arquivos corrompidos? (S/N): ");
            bool executarSfc = Console.ReadLine()?.Trim().ToUpper() == "S";

            Console.WriteLine("\n========================================");
            Console.WriteLine("Iniciando otimização baseada nas suas respostas...\n");

            List<string> etapasComErro = new List<string>();

            // ==========================================
            // 1. Limpar pastas temporárias
            // ==========================================
            if (executarLimpeza)
            {
                Console.WriteLine("[1/4] Limpando pastas temporárias...");
                try
                {
                    string tempUsuario = Path.GetTempPath();
                    string tempSistema = @"C:\Windows\Temp";

                    LimparDiretorioRecursivamente(tempUsuario);
                    LimparDiretorioRecursivamente(tempSistema);
                    Console.WriteLine("Limpeza de arquivos temporários concluída.\n");
                }
                catch (Exception ex)
                {
                    etapasComErro.Add("1");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"Erro na etapa 1 (Limpeza Temp): {ex.Message}");
                    Console.WriteLine("O processo continuará para a próxima etapa.\n");
                    Console.ResetColor();
                }
            }
            else
            {
                Console.WriteLine("[1/4] Etapa de limpeza de pastas ignorada.\n");
            }

            // ==========================================
            // 2. Interação - Plano de Energia
            // ==========================================
            if (executarEnergia)
            {
                Console.WriteLine("[2/4] Ativando plano de energia de Alto Desempenho...");
                try
                {
                    bool sucesso = ExecutarComandoSilencioso("powercfg", "/setactive 8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c");
                    if (sucesso)
                        Console.WriteLine("Plano de energia alterado com sucesso.\n");
                    else
                        throw new Exception("O comando powercfg retornou falha.");
                }
                catch (Exception ex)
                {
                    etapasComErro.Add("2");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"Erro na etapa 2 (Energia): {ex.Message}");
                    Console.WriteLine("O processo continuará para a próxima etapa.\n");
                    Console.ResetColor();
                }
            }
            else
            {
                Console.WriteLine("[2/4] Etapa de energia ignorada.\n");
            }

            // ==========================================
            // 3. Interação - DISM
            // ==========================================
            if (executarDism)
            {
                Console.WriteLine("[3/4] Iniciando DISM (Isso pode demorar um pouco)...");
                try
                {
                    int exitCodeDism = ExecutarComandoComOutput("DISM", "/Online /Cleanup-Image /RestoreHealth");

                    if (exitCodeDism == 0)
                        Console.WriteLine("DISM concluído com sucesso.\n");
                    else
                        throw new Exception($"O DISM finalizou com erros (Código {exitCodeDism}).");
                }
                catch (Exception ex)
                {
                    etapasComErro.Add("3");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"Erro na etapa 3 (DISM): {ex.Message}");
                    Console.WriteLine("O processo continuará para a próxima etapa.\n");
                    Console.ResetColor();
                }
            }
            else
            {
                Console.WriteLine("[3/4] Etapa DISM ignorada.\n");
            }

            // ==========================================
            // 4. SFC Scannow
            // ==========================================
            if (executarSfc)
            {
                Console.WriteLine("[4/4] Executando Verificador de Arquivos do Sistema (SFC Scannow)...");
                int sfcExitCode = -1;
                try
                {
                    sfcExitCode = ExecutarComandoComOutput("sfc", "/scannow");
                    if (sfcExitCode != 0)
                    {
                        etapasComErro.Add("4");
                    }
                    Console.WriteLine(); // Quebra de linha para organização
                }
                catch (Exception ex)
                {
                    etapasComErro.Add("4");
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Erro crítico na etapa 4 (SFC): {ex.Message}");
                    Console.ResetColor();
                }
            }
            else
            {
                Console.WriteLine("[4/4] Etapa SFC ignorada.\n");
            }

            // ==========================================
            // 5. Mensagem Final e Geração de Log
            // ==========================================
            Console.WriteLine("========================================");

            string mensagemLog = "";
            if (etapasComErro.Count == 0)
            {
                mensagemLog = "todas as etapas concluidas com sucesso";

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("PROCESSO CONCLUÍDO COM SUCESSO!");
                Console.WriteLine("As tarefas solicitadas foram executadas.");
            }
            else
            {
                string formatacaoEtapas = "";
                if (etapasComErro.Count == 1)
                {
                    formatacaoEtapas = etapasComErro[0];
                }
                else
                {
                    string ultimaEtapa = etapasComErro[etapasComErro.Count - 1];
                    etapasComErro.RemoveAt(etapasComErro.Count - 1);
                    formatacaoEtapas = string.Join(", ", etapasComErro) + " e " + ultimaEtapa;
                }

                mensagemLog = $"erro na etapa {formatacaoEtapas}";

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("PROCESSO CONCLUÍDO COM ALERTAS!");
                Console.WriteLine($"Houve falhas: {mensagemLog.ToUpper()}.");
                Console.WriteLine("Verifique o log do sistema em CBS.log para mais detalhes.");
            }

            Console.ResetColor();

            try
            {
                string caminhoLog = Path.Combine(AppContext.BaseDirectory, "OtimizadorLog.txt");
                string conteudoArquivo = $"[{DateTime.Now:dd/MM/yyyy HH:mm:ss}] - Resultado: {mensagemLog}{Environment.NewLine}";

                File.AppendAllText(caminhoLog, conteudoArquivo);
                Console.WriteLine($"\nLog salvo em: {caminhoLog}");
            }
            catch
            {
                Console.WriteLine("\n(Aviso: Não foi possível salvar o arquivo OtimizadorLog.txt).");
            }

            Console.WriteLine("========================================");
            Console.WriteLine("Pressione qualquer tecla para sair...");
            Console.ReadKey();
        }

        static void LimparDiretorioRecursivamente(string caminho)
        {
            if (!Directory.Exists(caminho)) return;

            string[] arquivos = Array.Empty<string>();
            try { arquivos = Directory.GetFiles(caminho); } catch { }

            foreach (string arquivo in arquivos)
            {
                try { File.Delete(arquivo); } catch { continue; }
            }

            string[] diretorios = Array.Empty<string>();
            try { diretorios = Directory.GetDirectories(caminho); } catch { }

            foreach (string diretorio in diretorios)
            {
                try
                {
                    LimparDiretorioRecursivamente(diretorio);
                    Directory.Delete(diretorio, false);
                }
                catch { continue; }
            }
        }

        static bool ExecutarComandoSilencioso(string executavel, string argumentos)
        {
            try
            {
               var startInfo = new ProcessStartInfo
{
    FileName = executavel,
    Arguments = argumentos,
    UseShellExecute = false,
    RedirectStandardOutput = true,
    RedirectStandardError = true,
    CreateNoWindow = true,
    StandardOutputEncoding = Console.OutputEncoding
};

                using var process = Process.Start(startInfo);
                process?.WaitForExit();
                return process?.ExitCode == 0;
            }
            catch { return false; }
        }

        static int ExecutarComandoComOutput(string executavel, string argumentos)
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = executavel,
                Arguments = argumentos,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                StandardOutputEncoding = System.Text.Encoding.GetEncoding(Console.OutputEncoding.CodePage)
            };

            using var process = new Process { StartInfo = startInfo };

            process.OutputDataReceived += (sender, e) => { if (e.Data != null) Console.WriteLine(e.Data); };
            process.ErrorDataReceived += (sender, e) => { if (e.Data != null) Console.WriteLine(e.Data); };

            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            process.WaitForExit();

            return process.ExitCode;
        }
    }
}