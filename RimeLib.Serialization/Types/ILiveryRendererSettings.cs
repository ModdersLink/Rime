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
	/// LiveryRendererSettings, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface ILiveryRendererSettings
	{
		/// <summary>
		/// The type of LiveryRendererSettings.IntermediateTextureWidth, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Excalibur, Roboto.<br/>
		/// int: 'Int32' from Genesis.<br/>
		/// </remarks>
		public union IntermediateTextureWidthUnion(uint, int);

		/// <summary>
		/// The type of LiveryRendererSettings.BakedTextureWidth, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Excalibur, Roboto.<br/>
		/// int: 'Int32' from Genesis.<br/>
		/// </remarks>
		public union BakedTextureWidthUnion(uint, int);

		/// <summary>
		/// The type of LiveryRendererSettings.BakedTextureHeight, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Excalibur, Roboto.<br/>
		/// int: 'Int32' from Genesis.<br/>
		/// </remarks>
		public union BakedTextureHeightUnion(uint, int);

		/// <summary>
		/// The type of LiveryRendererSettings.IntermediateTextureHeight, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Excalibur, Roboto.<br/>
		/// int: 'Int32' from Genesis.<br/>
		/// </remarks>
		public union IntermediateTextureHeightUnion(uint, int);

		/// <remarks>
		/// MaterialNameFilter: 'CString[]' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IList<string> MaterialNameFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemapLiveryAndDecalsRgbClearValue: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 1.0 in Excalibur.<br/>
		/// </remarks>
		float RemapLiveryAndDecalsRgbClearValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntermediateTextureWidth: 'UInt32' in Excalibur, Roboto, 'Int32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 4096 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IntermediateTextureWidthUnion IntermediateTextureWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BakedTextureWidth: 'UInt32' in Excalibur, Roboto, 'Int32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 2048 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		BakedTextureWidthUnion BakedTextureWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BakedTextureHeight: 'UInt32' in Excalibur, Roboto, 'Int32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 2048 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		BakedTextureHeightUnion BakedTextureHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntermediateTextureHeight: 'UInt32' in Excalibur, Roboto, 'Int32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 4096 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IntermediateTextureHeightUnion IntermediateTextureHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompressionQuality: 'Int32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 85 in Genesis.<br/>
		/// </remarks>
		int CompressionQuality
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
