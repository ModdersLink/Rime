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
	/// FileHeader, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IFileHeader :
		IDataContainer
	{
		/// <remarks>
		/// BuildInfo: 'BuildInfo' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { DataVersion: "00000000-0000-0000-0000-000000000000", Platform: 0, Changelist: 0, CompilerVersion: 0, CompilerType: 0 } in FC26.<br/>
		/// </remarks>
		IBuildInfo BuildInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnabledContentTypes: 'ContentType' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Inputs: false, SetplayData: false } in FC26.<br/>
		/// </remarks>
		IContentType EnabledContentTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
