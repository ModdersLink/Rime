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
	/// OpenPositionMarkupConfig, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Glacier.<br/>
	/// </remarks>
	public interface IOpenPositionMarkupConfig
	{
		/// <remarks>
		/// LedgePositionParams: '_type_0x466cef64' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { _field_0x5ed58638: { MaxSlopeAngle: 30.0, SampleSpacing: 0.1 }, _field_0xd70d2152: 0.1, _field_0x796286af: 1.5, _field_0xf35c35e0: 1.0, _field_0x2e7780bf: 0.35, _field_0x43cdf6ce: 0.4, _field_0x9c083da8: 2.0, _field_0x3eb33638: 0.5, _field_0x38930643: 0.3, _field_0xa7930db9: false } in Glacier.<br/>
		/// </remarks>
		I_type_0x466cef64 LedgePositionParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpacingParams: 'OpenPositionSpacingParams' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { _field_0xbd9d80fa: 1.25, _field_0xd20d8414: 3.0, _field_0xd5ee2cac: 0.5, _field_0x9891688e: 8.0 } in Glacier.<br/>
		/// </remarks>
		IOpenPositionSpacingParams SpacingParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OpenPositionParams: 'OpenPositionMarkupParams' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { VoxelSamplingStep: 2, _field_0x0a8ad3a0: 0.0, _field_0xfa186221: 0.0 } in Glacier.<br/>
		/// </remarks>
		IOpenPositionMarkupParams OpenPositionParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
