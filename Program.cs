

int concatenatedBinary(int n){
    const int mod = 1000000007;
    long long ans = 0;
    int i;
    int bitLength;

    for (i = 1; i <= n; i++)
    {
        bitLength = 32 - __builtin_clz(i);
        ans = ((ans << bitLength) | i) % mod;
    }

    return (int)ans;

}