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
	/// PursuitAndEscapePacingSchedule, declared in Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IPursuitAndEscapePacingSchedule :
		IPacingSchedule,
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// DistanceCurve: 'Vec3[]' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IList<IVec3> DistanceCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillScalarOverTimeCurve: 'Vec3[]' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IList<IVec3> SkillScalarOverTimeCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
