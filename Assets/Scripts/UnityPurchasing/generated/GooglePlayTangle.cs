// WARNING: Do not modify! Generated file.

namespace UnityEngine.Purchasing.Security {
    public class GooglePlayTangle
    {
        private static byte[] data = System.Convert.FromBase64String("7LhtMkCQ0ydT6eVzoN6QbH956KKYNllXGen6zDxLNLSH03hr/EFF0AbBb82YDvAvrgmoaUxW3pBDQJaIA7EyEQM+NToZtXu1xD4yMjI2MzCxMjwzA7EyOTGxMjIzh1TzCTkfMLQ8OW/fw2sv2mIzq2zQUcQ/yXjceFBED9fbkM5MnrPcfafkiIzkvXCW6t5EJUMLgyq18U13py1DDKcPXJsoL2U1SsYHErlHca/9XCLBCrgMCpKOWst8TByvXDurRTnYGqkms98IKnn2zt6qfmcnOudDnJqt13ckIgzcnJ9fsQHWR3OJchded7+tao4fIgdw2lKOqpvbW+Lt5LxYkF1/9rJgDbLuEiqMoE0qqU2P2VFsScgdnOW/2f05Gh+MQDEwMjMy");
        private static int[] order = new int[] { 2,7,11,11,7,11,12,7,11,11,13,12,12,13,14 };
        private static int key = 51;

        public static readonly bool IsPopulated = true;

        public static byte[] Data() {
        	if (IsPopulated == false)
        		return null;
            return Obfuscator.DeObfuscate(data, order, key);
        }
    }
}
