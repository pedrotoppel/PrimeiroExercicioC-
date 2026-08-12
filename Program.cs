// See https://aka.ms/new-console-template for more information
int cont = 0;

while(cont != 1){

    Console.WriteLine("====== MENU ========");
    Console.WriteLine("1- Area Retangulo");
    Console.WriteLine("2- Conversor de Moeda");
    Console.WriteLine("3- Maior Numero");
    Console.WriteLine("4- Analisar Idade");
    Console.WriteLine("5- Fibonacci");
    Console.WriteLine("6- Tabuada");
    Console.WriteLine("7- Validador de Senha");
    Console.WriteLine("10- Sair");
    Console.WriteLine("====================");

    Console.Write("Digite sua escolha: ");
    int escolha = int.Parse(Console.ReadLine());


    switch(escolha){

        case 1:
                Console.Write("Digite a altura do retângulo: ");
                int altura = int.Parse(Console.ReadLine());
                Console.Write("Digite a largura do retângulo: ");
                int largura = int.Parse(Console.ReadLine());

                int area = altura * largura;

                Console.WriteLine($"A area do retangulo é: {area}");
            break;

        case 2:

                Console.Write("Digite um valor em real: ");
                decimal valorReal = decimal.Parse(Console.ReadLine());

                decimal Dolar = valorReal / 5.17m;
                decimal Euro = valorReal / 6.14m;
                decimal Peso = valorReal / 0.05m;

                Console.WriteLine($"O valor em Dolar: {Math.Round(Dolar, 2)}");
                Console.WriteLine($"O valor em Euro: {Math.Round(Euro, 2)}");
                Console.WriteLine($"O valor em Peso: {Math.Round(Peso, 2)}");
            break;

        case 3:
            Console.Write("Digite o numero 1: ");
            int numero1 = int.Parse(Console.ReadLine());
            Console.Write("Digite o numero 2: ");
            int numero2 = int.Parse(Console.ReadLine());

            if(numero1 > numero2){
                Console.WriteLine($"O maior numero é: {numero1}");
            }else{
                Console.WriteLine($"O maior numero é: {numero2}");
            }
            break;
        case 4:
            Console.Write("Digite a sua idade: ");
            int idade = int.Parse(Console.ReadLine());

            if(idade <= 13){
                Console.WriteLine("Você é um Kid!");
            }else if(idade < 18){
                Console.WriteLine("Você é um Adolescente!");
            }else if(idade <= 60){
                Console.WriteLine("Você é um Adulto!");
            }else{
                Console.WriteLine("Velho!");
            }

            break;
        case 5:
            Console.Write("Digite um numero inteiro: ");
            int numero = int.Parse(Console.ReadLine());

            int numeroAnterior = 0;
            int numeroAtual = 0;

            for(int i = 0; i < numero; i++){

                int proximoNumero = numeroAtual + numeroAnterior;
                Console.WriteLine(proximoNumero);
                if(numeroAtual == 0){
                    numeroAtual++;
                }else{
                    numeroAnterior = numeroAtual;
                    numeroAtual = proximoNumero;
                }
            }
            break;
        case 6:
            Console.Write("Digite um numero inteiro: ");
            int n1 = int.Parse(Console.ReadLine());

            for(int i = 1; i <= 10; i++){
                int valor = n1 * i;
                Console.WriteLine($"{n1} X {i} = {valor}");
            }
            break;
        case 7:
            string senha = "Senha123";
            int tentativas = 0;

            while(tentativas < 3){
                Console.Write("Digite uma senha: ");
                string tentativa = Console.ReadLine();

                if(tentativa == senha){
                    Console.WriteLine("Acertou!");
                    break;
                }else{
                    Console.WriteLine($"Errou! {2 - tentativas} tentativas restantes");
                }
                tentativas++;
            }            

            if(tentativas >= 3){
                Console.WriteLine("Você excedeu o limite de tentativas!");
            }

            break;
        case 8:
            int cont1 = 1;
            int soma = 0;
            int media = 0;
            int bigger = 0;

            while(cont1 != 0){
                Console.Write("Digite um numero inteiro: ");
                cont1 = int.Parse(Console.ReadLine());

                if(cont1 != 0){
                    soma+=cont1;
                    media++;
                    if(cont1 > bigger){
                        bigger = cont1;
                    }
                }
            }

            Console.WriteLine($"Soma de todos: {soma}");
            Console.WriteLine($"Media de todos: {soma  / media}");
            Console.WriteLine($"Maior de todos: {bigger}");

            break;
        case 9:

            Console.Write("Digite um numero inteiro: ");
            int riscos = int.Parse(Console.ReadLine());

            for(int i = 0; i <= riscos; i++){
                for(int j = 0; j < i; j++){
                    Console.Write("*");
                }
                Console.WriteLine("");
            }

            break;
        case 10:
            cont = 1;
            Console.WriteLine("Obrigado por Usar");
            break;
    }

}

