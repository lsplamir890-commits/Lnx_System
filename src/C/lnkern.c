#include "Cosmos.h"

int Buffer_Cnt()
{
    return sysBffrCnter(64,64); // useless shit
}
int Kernel_C(unsigned long rip, unsigned long rsp)
{
    CosmosInit(rip,rsp);
    return 1; // failed bc it doesnt have anything to do like always, IT NEVER HAS NOTHING TO DO like
}
