using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocketTest
{
        /// <summary>
        /// 消息管理类
        /// </summary>
        public class MsgManager
        {
            // ② 正确定义 List<string> list_msg 字段用于保存历史消息（4分）
            public List<string> list_msg = new List<string>();

            /// <summary>
            /// 添加消息
            /// </summary>
            public void AddMsg(string msg)
            {
                if (!string.IsNullOrEmpty(msg))
                {
                    list_msg.Add(msg);
                }
            }
        }

    
}
