//这是测试，一个错误的修改。

            Random r = new Random();
            int secretNum = r.Next(1, 101); // 1~100，包含两端
            int guessNum = 0;
            int count = 0;

            Console.WriteLine("欢迎来到猜数字游戏！");
            Console.WriteLine("我已经生成了一个1-100之间的数字，猜猜看是多少？");

            while (guessNum != secretNum)
            {
                Console.Write("请输入你猜的数字：");
                string input = Console.ReadLine();

                // 先判断能不能转成数字
                if (!int.TryParse(input, out guessNum))
                {
                    Console.WriteLine("❌ 输入不是数字，请重新输入！");
                    continue;
                }

                // 判断范围
                if (guessNum < 1 || guessNum > 100)
                {
                    Console.WriteLine("❌ 数字要在 1～100 之间！");
                    continue;
                }

                count++; // 合法猜测才计数

                if (guessNum < secretNum)
                {
                    Console.WriteLine("太小啦！");
                }
                else if (guessNum > secretNum)
                {
                    Console.WriteLine("太大啦！");
                }
            }

            Console.WriteLine($"猜对啦！答案就是 {secretNum}，你一共猜了 {count} 次");

