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
	/// StarshipSubSystemsData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IStarshipSubSystemsData :
		IStarshipBaseConfig
	{
		/// <remarks>
		/// Master: 'StarshipSubSystemData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipSubSystemData? Master
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubsystemsDisabledAffector: 'AffectorAsset' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IAffectorAsset? SubsystemsDisabledAffector
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisabledStateHealthRegenPerTap: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? DisabledStateHealthRegenPerTap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisabledStateHealthRegenRateDuringHold: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? DisabledStateHealthRegenRateDuringHold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisabledStateMaxHealthRegenFromInput: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? DisabledStateMaxHealthRegenFromInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReduceDisabledStateTimeInput: 'Int32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 228925737 in Incom.<br/>
		/// </remarks>
		int ReduceDisabledStateTimeInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
