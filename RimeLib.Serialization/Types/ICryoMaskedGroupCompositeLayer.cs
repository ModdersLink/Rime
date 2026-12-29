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
	/// CryoMaskedGroupCompositeLayer, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface ICryoMaskedGroupCompositeLayer :
		ICryoGroupCompositeLayer
	{
		/// <summary>
		/// The type of CryoMaskedGroupCompositeLayer.AChannelHSL, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICroyoAdjustmentHSL: 'CroyoAdjustmentHSL' from Madden25.<br/>
		/// ICryoAdjustmentHSL: 'CryoAdjustmentHSL' from Madden26.<br/>
		/// </remarks>
		public union AChannelHSLUnion(ICroyoAdjustmentHSL, ICryoAdjustmentHSL);

		/// <summary>
		/// The type of CryoMaskedGroupCompositeLayer.BChannelHSL, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICroyoAdjustmentHSL: 'CroyoAdjustmentHSL' from Madden25.<br/>
		/// ICryoAdjustmentHSL: 'CryoAdjustmentHSL' from Madden26.<br/>
		/// </remarks>
		public union BChannelHSLUnion(ICroyoAdjustmentHSL, ICryoAdjustmentHSL);

		/// <summary>
		/// The type of CryoMaskedGroupCompositeLayer.RChannelHSL, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICroyoAdjustmentHSL: 'CroyoAdjustmentHSL' from Madden25.<br/>
		/// ICryoAdjustmentHSL: 'CryoAdjustmentHSL' from Madden26.<br/>
		/// </remarks>
		public union RChannelHSLUnion(ICroyoAdjustmentHSL, ICryoAdjustmentHSL);

		/// <summary>
		/// The type of CryoMaskedGroupCompositeLayer.GChannelHSL, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICroyoAdjustmentHSL: 'CroyoAdjustmentHSL' from Madden25.<br/>
		/// ICryoAdjustmentHSL: 'CryoAdjustmentHSL' from Madden26.<br/>
		/// </remarks>
		public union GChannelHSLUnion(ICroyoAdjustmentHSL, ICryoAdjustmentHSL);

		/// <remarks>
		/// MaskTextureName: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "" in Madden25.<br/>
		/// </remarks>
		new string MaskTextureName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AChannelHSL: 'CroyoAdjustmentHSL' in Madden25, 'CryoAdjustmentHSL' in Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { Lightness: 0.0, Hue: 0.0, Saturation: 0.0 } in Madden25.<br/>
		/// </remarks>
		new AChannelHSLUnion AChannelHSL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BChannelHSL: 'CroyoAdjustmentHSL' in Madden25, 'CryoAdjustmentHSL' in Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { Lightness: 0.0, Hue: 0.0, Saturation: 0.0 } in Madden25.<br/>
		/// </remarks>
		new BChannelHSLUnion BChannelHSL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RChannelHSL: 'CroyoAdjustmentHSL' in Madden25, 'CryoAdjustmentHSL' in Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { Lightness: 0.0, Hue: 0.0, Saturation: 0.0 } in Madden25.<br/>
		/// </remarks>
		new RChannelHSLUnion RChannelHSL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GChannelHSL: 'CroyoAdjustmentHSL' in Madden25, 'CryoAdjustmentHSL' in Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { Lightness: 0.0, Hue: 0.0, Saturation: 0.0 } in Madden25.<br/>
		/// </remarks>
		new GChannelHSLUnion GChannelHSL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseForStencilMask: 'Boolean' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: false in Madden25.<br/>
		/// </remarks>
		bool UseForStencilMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaskMode: 'CryoTextureMaskMode' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// </remarks>
		new CryoTextureMaskMode MaskMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
