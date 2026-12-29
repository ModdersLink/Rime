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
	/// SpecificCapitalShipKillerKillData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface ISpecificCapitalShipKillerKillData :
		IKillData
	{
		/// <remarks>
		/// Modes: 'SpecificCapitalShipKillerKillModeData[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<ISpecificCapitalShipKillerKillModeData?> Modes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CapitalShipDataInstanceGuid: 'Guid' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Incom.<br/>
		/// </remarks>
		Guid CapitalShipDataInstanceGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TotalProbability: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.0 in Incom.<br/>
		/// </remarks>
		float TotalProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
