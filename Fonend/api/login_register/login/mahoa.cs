using System;
using System.Numerics;

namespace Fonend.api.mahoa
{
    public class DiffieHellmanCustom
    {
        private BigInteger p = 23; // Số nguyên tố lớn (Phải khớp với Backend)
        private BigInteger g = 5;  // Số gốc (Phải khớp với Backend)

        public BigInteger CreatePrivateKey() => new Random().Next(1, 10);

        public BigInteger CreatePublicKey(BigInteger privateKey)
            => CustomModPow(g, privateKey, p);

        public BigInteger DeriveSharedSecret(BigInteger otherPublicKey, BigInteger myPrivateKey)
            => CustomModPow(otherPublicKey, myPrivateKey, p);

        private BigInteger CustomModPow(BigInteger baseValue, BigInteger exponent, BigInteger modulus)
        {
            if (modulus == 1) return 0;
            BigInteger result = 1;
            baseValue %= modulus;
            while (exponent > 0)
            {
                if (exponent % 2 == 1) result = (result * baseValue) % modulus;
                exponent >>= 1;
                baseValue = (baseValue * baseValue) % modulus;
            }
            return result;
        }
    }
}