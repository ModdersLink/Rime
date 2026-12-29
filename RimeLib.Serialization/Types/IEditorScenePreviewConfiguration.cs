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
	/// EditorScenePreviewConfiguration, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Morrison.<br/>
	/// </remarks>
	public interface IEditorScenePreviewConfiguration :
		ISystemSettings,
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ObjectPreviewVisualEnvironmentPath: 'CString' in Beyond.<br/>
		/// Flags: LayoutImmutable in Beyond.<br/>
		/// Default: "Systems/WorldRender/VisualEnvironment/ObjectPreview" in Beyond.<br/>
		/// </remarks>
		string ObjectPreviewVisualEnvironmentPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
