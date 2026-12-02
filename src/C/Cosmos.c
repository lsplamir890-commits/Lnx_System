typedef unsigned short char16_t;
typedef unsigned long uint64_t;
uint64_t capacity = 200;
int CosmosInit(unsigned long rip, unsigned long rsp)
{
    //this is empty since theres nothing important to do yet
    //WriteToBuffer("[ OK ] libc init sccesfll", buffer);
    //enter_user_mode(rip,rsp);
    return 0;
}
// void enter_user_mode(unsigned long rip, unsigned long rsp)
// {
//     __asm__ volatile (
//         "pushq $0x2B\n\t"  
//         "pushq %1\n\t"     
//         "pushq $0x202\n\t"  
//         "pushq $0x33\n\t"   
//         "pushq %0\n\t"      
//         "iretq"
//         : : "r"(rip), "r"(rsp)
//     );
// }

int sysBffrCnter(int buffer, int using)
{
    
    return buffer += using;
    
}
int Console_WriteLine(const char* text, char* bffr)
{
   

    uint64_t i = 0;
    while (text[i] != '\0' && i + 1 < capacity)
    {
        bffr[i] = bffr[0];
        i++;
    }
    bffr[i] = '\0';
    return (int)i;
}
int WriteToBuffer(const char* text, char* bffr)
{
   uint64_t i = 0;
   while(text[i] != '\0' &&  i + 1 < capacity)
   {
        bffr[i] = text[i];
        i++;
   }
   bffr[i] = '\0';
   return (int)i;
}