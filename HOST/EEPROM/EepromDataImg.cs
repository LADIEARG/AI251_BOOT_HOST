using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HOST
{
    public class EepromDataImg
    {
        private byte[] data = null;
        private uint? add = null;
        private List<byte[]> blocks = new List<byte[]>();
        private List<uint> adds = new List<uint>();
        private const ushort blockSize = 16;
        private const uint size = 9728;

        public List<byte[]> Blocks { get => blocks; /*set => bloques = value; */}
        public List<uint> Adds { get => adds; /*set => adds = value; */}
        public static uint BlockNum => size / blockSize;
        public static ushort BlockSize => blockSize;
        public static uint SIZE => size;

        public EepromDataImg(uint add, byte[] data)
        {
            if (data.Length == SIZE)
            {
                this.data = data;
                this.add = add;
                for (int i = 0; i < data.Length; i += blockSize)
                {                    
                    adds.Add(add+(uint)i);
                    byte[] bloque = new byte[blockSize];
                    Array.Copy(data, i, bloque, 0, blockSize);
                    blocks.Add(bloque);
                }
            }            
        }   

    }
}
