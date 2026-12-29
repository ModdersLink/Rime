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
	/// FifaAttendanceEntityData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IFifaAttendanceEntityData :
		IEntityData
	{
		/// <remarks>
		/// PartTypesToCull: 'CrowdPartType[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<CrowdPartType> PartTypesToCull
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Attendance: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 100 in FC25.<br/>
		/// </remarks>
		int Attendance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UniformScale: 'Float32' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 1.0 in FC25.<br/>
		/// </remarks>
		float UniformScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowReducedAttention: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// </remarks>
		bool AllowReducedAttention
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
