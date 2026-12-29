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
	/// ScenePreviewStateStorageTypeOverride, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Glacier, Morrison.<br/>
	/// </remarks>
	public interface IScenePreviewStateStorageTypeOverride
	{
		/// <remarks>
		/// TypeName: 'CString' in Beyond, Glacier, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Morrison, none in Glacier.<br/>
		/// Default: "" in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		string TypeName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Storage: 'ScenePreviewStateStorage' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		ScenePreviewStateStorage Storage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
