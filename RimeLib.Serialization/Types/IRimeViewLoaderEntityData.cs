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
	/// RimeViewLoaderEntityData, declared in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
	/// Default of ReferenceObjectData.ProbeTargetDensity: 0 in Dingo, FC26, Glacier.<br/>
	/// </remarks>
	public interface IRimeViewLoaderEntityData :
		ILogicReferenceObjectData
	{
		/// <remarks>
		/// Slot: 'RimeViewSlotAsset' in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IRimeViewSlotAsset? Slot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransitionDirection: 'ViewTransitionDirection' in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Kingston, Madden25, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: -982341978 in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Talladega.<br/>
		/// </remarks>
		ViewTransitionDirection TransitionDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutomaticCacheUnloadTimeout: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		float AutomaticCacheUnloadTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowViewCaching: 'Boolean' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		bool AllowViewCaching
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
