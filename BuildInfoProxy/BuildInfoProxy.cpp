#include <windows.h>

#include <stdio.h>

// Frostbite BuildInfo class. Older builds have no build date, and Mirror's Edge Catalyst
// has another number at the end, which moves nothing.

class BuildInfo
{
public:
	virtual const char* getBranchName() const;
	virtual const char* getLicenseeId() const;
	virtual int getChangelist() const;
	virtual int getFrostbiteChangelist() const;
	virtual const char* getFrostbiteRelease() const;
	virtual const char* getUsername() const;
	virtual const char* getBuildTime() const;
	virtual const char* getBuildDate() const;
	virtual const char* getBuildIsoDate() const;
};

// The BuildInfo class of Battlefield Hardline, with a second branch name before the changelist.
class HardlineBuildInfo
{
public:
	virtual const char* getBranchName() const;
	virtual const char* getLicenseeId() const;
	virtual const char* getBranchName2() const;
	virtual int getChangelist() const;
	virtual int getFrostbiteChangelist() const;
	virtual const char* getFrostbiteRelease() const;
	virtual const char* getUsername() const;
	virtual const char* getBuildTime() const;
	virtual const char* getBuildDate() const;
	virtual const char* getBuildIsoDate() const;
};

typedef BuildInfo* (*getBuildInfo_t)();

// Proxy functions.

BuildInfo* GetBuildInfo(HMODULE p_Library)
{
	auto s_Function = GetProcAddress(p_Library, "getBuildInfo");

	if (!s_Function)
		return nullptr;

	return ((getBuildInfo_t)s_Function)();
}

// Whether the third function returns a second branch name, which is a text in the library.
// In the other games it returns the changelist, which is no address in the library.
bool HasSecondBranchName(HMODULE p_Library, const BuildInfo* p_BuildInfo)
{
	auto s_Name = reinterpret_cast<const HardlineBuildInfo*>(p_BuildInfo)->getBranchName2();

	HMODULE s_Owner = nullptr;
	return GetModuleHandleExA(GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS | GET_MODULE_HANDLE_EX_FLAG_UNCHANGED_REFCOUNT, s_Name, &s_Owner)
		&& s_Owner == p_Library;
}

template <class T>
void PrintBuildInfo(const T* p_BuildInfo, bool p_OldBuild)
{
	printf("%s\n", p_BuildInfo->getBranchName());
	printf("%s\n", p_BuildInfo->getLicenseeId());
	printf("%d\n", p_BuildInfo->getChangelist());
	printf("%d\n", p_BuildInfo->getFrostbiteChangelist());
	printf("%s\n", p_BuildInfo->getFrostbiteRelease());
	printf("%s\n", p_BuildInfo->getUsername());
	printf("%s\n", p_BuildInfo->getBuildTime());

	if (!p_OldBuild)
	{
		printf("%s\n", p_BuildInfo->getBuildDate());
		printf("%s\n", p_BuildInfo->getBuildIsoDate());
	}
}

int ExceptionFilter(int p_Code, PEXCEPTION_POINTERS p_Ex)
{
	return EXCEPTION_EXECUTE_HANDLER;
}

int main(int argc, char** argv)
{
	if (argc != 2)
	{
		printf("Usage: BuildInfoProxy.exe <build info library>\n");
		return 1;
	}

	auto s_Library = LoadLibraryA(argv[1]);
	auto s_BuildInfo = s_Library ? GetBuildInfo(s_Library) : nullptr;

	if (!s_BuildInfo)
	{
		printf("0\n");
		return 0;
	}

	// The first line says how many lines follow.
	if (HasSecondBranchName(s_Library, s_BuildInfo))
	{
		auto s_Hardline = reinterpret_cast<const HardlineBuildInfo*>(s_BuildInfo);

		printf("10\n");
		PrintBuildInfo(s_Hardline, false);
		printf("%s\n", s_Hardline->getBranchName2());
		return 0;
	}

	auto s_OldBuild = true;

	__try
	{
		if (s_BuildInfo->getBuildDate() != nullptr)
			s_OldBuild = false;
	}
	__except (ExceptionFilter(GetExceptionCode(), GetExceptionInformation()))
	{
		s_OldBuild = true;
	}

	if (s_OldBuild)
		printf("7\n");
	else
		printf("9\n");

	PrintBuildInfo(s_BuildInfo, s_OldBuild);

	return 0;
}