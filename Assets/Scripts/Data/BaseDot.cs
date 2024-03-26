public interface BaseDot
{
    int IdDot { get; set; }
    int IdCell { get; set; }
    bool IsStart { get; set; }

    void AnimDot(TypeAction typeAction);
}