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
            
            Console.Title = "Otimizador do Windows";
            Console.WriteLine("========================================");
            Console.WriteLine("         OTIMIZADOR DO WINDOWS 1.3      ");
            Console.WriteLine("========================================\n");

            // Lista para registrar quais etapas falharam
            List<string> etapasComErro = new List<string>();

            // ==========================================
            // 1. Limpar pastas temporárias
            // ==========================================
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

            // ==========================================
            // 2. Interação - Plano de Energia
            // ==========================================
            Console.Write("[2/4] Deseja ativar o plano de energia de Alto Desempenho? (S/N): ");
            string respostaEnergia = Console.ReadLine()?.Trim().ToUpper() ?? "";
            if (respostaEnergia == "S")
            {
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
                Console.WriteLine("Etapa de energia ignorada.\n");
            }

            // ==========================================
            // 3. Interação - DISM
            // ==========================================
            Console.Write("[3/4] Deseja executar a reparação da imagem do Windows (DISM)? (S/N): ");
            string respostaDism = Console.ReadLine()?.Trim().ToUpper() ?? "";
            if (respostaDism == "S")
            {
                try
                {
                    Console.WriteLine("\nIniciando DISM (Isso pode demorar um pouco)...");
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
                Console.WriteLine("Etapa DISM ignorada.\n");
            }

            // ==========================================
            // 4. SFC Scannow (Obrigatório)
            // ==========================================
            Console.WriteLine("[4/4] Executando Verificador de Arquivos do Sistema (SFC Scannow)...");
            Console.WriteLine("Iniciando varredura...\n");

            int sfcExitCode = -1;
            try
            {
                sfcExitCode = ExecutarComandoComOutput("sfc", "/scannow");
                if (sfcExitCode != 0)
                {
                    etapasComErro.Add("4");
                }
            }
            catch (Exception ex)
            {
                etapasComErro.Add("4");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Erro crítico na etapa 4 (SFC): {ex.Message}");
                Console.ResetColor();
            }

            // ==========================================
            // 5. Mensagem Final e Geração de Log
            // ==========================================
            Console.WriteLine("\n========================================");

            // Geração da mensagem de log
            string mensagemLog = "";
            if (etapasComErro.Count == 0)
            {
                mensagemLog = "todas as etapas concluidas com sucesso";

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("PROCESSO CONCLUÍDO COM SUCESSO!");
                Console.WriteLine("Os arquivos do sistema estão íntegros ou foram reparados.");
            }
            else
            {
                // Formatação para ficar "erro na etapa 1 e 2" ou "erro na etapa 1, 2 e 4"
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

            // Salvando o arquivo de log no mesmo local do executável
            try
            {
                string caminhoLog = Path.Combine(AppContext.BaseDirectory, "OtimizadorLog.txt");
                string conteudoArquivo = $"[{DateTime.Now:dd/MM/yyyy HH:mm:ss}] - Resultado: {mensagemLog}{Environment.NewLine}";

                File.AppendAllText(caminhoLog, conteudoArquivo);
                Console.WriteLine($"\nLog salvo em: {caminhoLog}");
            }
            catch
            {
                Console.WriteLine("\n(Aviso: Não foi possível salvar o arquivo OtimizadorLog.txt, possivelmente o pendrive está protegido contra gravação).");
            }

            Console.WriteLine("========================================");
            Console.WriteLine("Pressione qualquer tecla para sair...");
            Console.ReadKey();
        }

        /// <summary>
        /// Limpa diretórios de forma robusta e recursiva.
        /// </summary>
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

        /// <summary>
        /// Executa um comando em background e retorna TRUE se teve sucesso.
        /// </summary>
        static bool ExecutarComandoSilencioso(string executavel, string argumentos)
        {
            try
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = executavel,
                    Arguments = argumentos,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = Process.Start(startInfo);
                process?.WaitForExit();
                return process?.ExitCode == 0;
            }
            catch { return false; }
        }

        /// <summary>
        /// Executa um comando capturando sua saída em tempo real.
        /// </summary>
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