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
	/// ScenePreviewSavedSettingsForContext, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Morrison.<br/>
	/// </remarks>
	public interface IScenePreviewSavedSettingsForContext :
		IDataContainer
	{
		/// <remarks>
		/// Settings: 'ScenePreviewSettingsBase[]' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IList<IScenePreviewSettingsBase?> Settings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreviewContextId: 'Int32' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		int PreviewContextId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
