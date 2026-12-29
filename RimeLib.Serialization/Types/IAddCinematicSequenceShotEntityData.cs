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
	/// AddCinematicSequenceShotEntityData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IAddCinematicSequenceShotEntityData :
		IEntityData
	{
		/// <remarks>
		/// ShotToAdd: 'CinematicSequenceTimelineData' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICinematicSequenceTimelineData ShotToAdd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreShotIfInCoolDown: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// </remarks>
		bool IgnoreShotIfInCoolDown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinSpecPCOption: 'MinSpecPCAddOptions' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// </remarks>
		MinSpecPCAddOptions MinSpecPCOption
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
