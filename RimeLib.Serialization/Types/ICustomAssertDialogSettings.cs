///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// CustomAssertDialogSettings, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface ICustomAssertDialogSettings :
		IDataContainer
	{
		/// <remarks>
		/// CrashDumpTypeRequestServer: 'CString' in Incom, Walrus.<br/>
		/// Flags: AlwaysPersist | Exposed | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: "dice-biometrics.dice.ad.ea.com:14003" in Incom, Walrus.<br/>
		/// </remarks>
		string CrashDumpTypeRequestServer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BiometricsUrl: 'CString' in Incom, Walrus.<br/>
		/// Flags: AlwaysPersist | Exposed | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: "http://dice-biometrics.dice.ad.ea.com/Walrus/?CurrentPlugin=EA.F4Plugins.F4Plugin&amp;SessionID=" in Incom, Walrus.<br/>
		/// </remarks>
		string BiometricsUrl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreateJiraUrl: 'CString' in Incom, Walrus.<br/>
		/// Flags: AlwaysPersist | Exposed | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: "http://dice-biometrics.dice.ad.ea.com/Walrus/Default.aspx?CurrentPlugin=EA.FileABugPlugin.FileABugPlugin" in Incom, Walrus.<br/>
		/// </remarks>
		string CreateJiraUrl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AsyncCallstackResolution: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: true in Incom, Walrus.<br/>
		/// </remarks>
		bool AsyncCallstackResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
