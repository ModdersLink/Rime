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
	/// StagePreviewSettings, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of SystemSettings.Name: "StagePreview" in Contact.<br/>
	/// </remarks>
	public interface IStagePreviewSettings :
		ISystemSettings
	{
		/// <remarks>
		/// OnGameStates: 'StagePreviewGameState[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IStagePreviewGameState> OnGameStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
