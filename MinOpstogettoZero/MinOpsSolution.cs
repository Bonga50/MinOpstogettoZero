using System;
using System.Collections.Generic;
using System.Text;

namespace MinOpstogettoZero
{
    internal class MinOpsSolution
    {
        public int MinOperations(int n)
        {
            
            string binaryN = Convert.ToString(n, 2);
            char[] binaryChars = binaryN.ToCharArray();
            int steps = 0;
            int numOnes = 0;
            for (int i = binaryChars.Length-1; i >= 0; i--)
            {

                //find the last 1, if its alone 010, we can remove it, if its 11...1, we replace it with 10...0
                if (binaryChars[i] == '1')
                {
                    numOnes++;
                }
                else
                {
                    if (numOnes==1)
                    {
                        numOnes = 0;
                        steps++;
                        binaryChars[i+1] = '0';

                    }
                    else if (numOnes>1)
                    {

                        for (int j = i+1; j <i+numOnes+1; j++)
                        {
                            binaryChars[j] = '0';
                        }
                        steps++;
                        binaryChars[i] = '1';
                        numOnes = 0;
                        i++;
                    }
                }
                

            }

            if (numOnes == 1)
            {
                numOnes = 0;
                steps++;
                binaryChars[0] = '0';

            }
            else if (numOnes > 1)
            {

                for (int j = 0; j < numOnes; j++)
                {
                    binaryChars[j] = '0';
                }
                steps++;
                binaryChars[0] = '1';
                steps++;
                binaryChars[0] = '0';
                numOnes = 0;
            }


            return steps;


        }
    }
}
