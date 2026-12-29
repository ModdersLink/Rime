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
	/// MusculatureClenchAsset, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// Default of MusculatureBaseMuscleAsset.RenderDebugLine: false in FC26.<br/>
	/// </remarks>
	public interface IMusculatureClenchAsset :
		IMusculatureBaseMuscleAsset
	{
		/// <remarks>
		/// ClenchInfo: 'MuscleClenchJointDefinitionAsset[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IMuscleClenchJointDefinitionAsset?> ClenchInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
