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
	/// FormationTarget, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in NFS12.<br/>
	/// </remarks>
	public interface IFormationTarget
	{
		/// <remarks>
		/// OffsetX: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0.0 in NFS12.<br/>
		/// </remarks>
		float OffsetX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffsetZ: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0.0 in NFS12.<br/>
		/// </remarks>
		float OffsetZ
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowedTacticTypes: 'TacticTypeFilter' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { SideRam: false, BrakeCheck: false, HandbrakeSlide: false, Shoot: false } in NFS12.<br/>
		/// </remarks>
		ITacticTypeFilter AllowedTacticTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
