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
	/// DynamicCoverComponentData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IDynamicCoverComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// CoverList: 'DynamicCover[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IDynamicCover> CoverList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivationParams: 'DynamicCoverActivationParams' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { MaxLeanAngle: 10.0, ActivationDelay: 0.5, MaxLeanAngleCosine: 0.0, TranslationTolerance: 0.05, RotationTolerance: 5.0 } in Glacier.<br/>
		/// </remarks>
		IDynamicCoverActivationParams ActivationParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
