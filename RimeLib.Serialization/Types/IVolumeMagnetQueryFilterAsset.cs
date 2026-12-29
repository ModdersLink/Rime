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
	/// VolumeMagnetQueryFilterAsset, declared in FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IVolumeMagnetQueryFilterAsset :
		ICommandQueryFilterAsset
	{
		/// <remarks>
		/// FromInput: 'FilterInputAsset' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IFilterInputAsset? FromInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ToInput: 'FilterInputAsset' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IFilterInputAsset? ToInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrajectoryInput: 'FilterInputAsset' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IFilterInputAsset? TrajectoryInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MagnetBus: 'MagnetResultBusAsset' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IMagnetResultBusAsset? MagnetBus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinDistance: 'Float32' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float MinDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDistance: 'Float32' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float MaxDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
