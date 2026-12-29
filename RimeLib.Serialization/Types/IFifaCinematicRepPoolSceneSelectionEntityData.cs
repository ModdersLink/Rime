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
	/// FifaCinematicRepPoolSceneSelectionEntityData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IFifaCinematicRepPoolSceneSelectionEntityData :
		IEntityData
	{
		/// <remarks>
		/// AvailableScenes: 'FifaCinematicSceneSelectionEntry[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IFifaCinematicSceneSelectionEntry> AvailableScenes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FallbackSceneSelectionBehaviour: 'FallbackSceneSelectionBehaviour' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 5 in FC25.<br/>
		/// </remarks>
		FallbackSceneSelectionBehaviour FallbackSceneSelectionBehaviour
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChoiceName: 'CString' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		string ChoiceName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
