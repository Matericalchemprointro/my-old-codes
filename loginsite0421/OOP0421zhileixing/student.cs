namespace OOP0421zhileixing
{
    public class student
    {
        public string name {  get; set; }
        public int age {  get; set; }
        public int Height { get; set; }
        public int Weight { get; set; }

        // 添加一个克隆方法
        public student Clone()
        {
            return new student()
            {
                name = this.name,
                Height = this.Height,
                Weight = this.Weight
            };
        }


    }
}