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
	/// GeneratedTextureEntityAbstractData, declared in FC25, FC26, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IGeneratedTextureEntityAbstractData :
		IEntityData
	{
		/// <summary>
		/// The type of GeneratedTextureEntityAbstractData.CompressedFormat, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableFormat: 'PlatformScalableFormat' from FC25, FC26, Madden25, Madden26.<br/>
		/// RenderFormat: 'RenderFormat' from Talladega.<br/>
		/// </remarks>
		public union CompressedFormatUnion(IPlatformScalableFormat, RenderFormat);

		/// <summary>
		/// The type of GeneratedTextureEntityAbstractData.Width, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableInt: 'PlatformScalableInt' from FC25, FC26, Madden25, Madden26.<br/>
		/// int: 'Int32' from Talladega.<br/>
		/// </remarks>
		public union WidthUnion(IPlatformScalableInt, int);

		/// <summary>
		/// The type of GeneratedTextureEntityAbstractData.Height, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableInt: 'PlatformScalableInt' from FC25, FC26, Madden25, Madden26.<br/>
		/// int: 'Int32' from Talladega.<br/>
		/// </remarks>
		public union HeightUnion(IPlatformScalableInt, int);

		/// <summary>
		/// The type of GeneratedTextureEntityAbstractData.MipMapCount, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableInt: 'PlatformScalableInt' from FC25, FC26, Madden25, Madden26.<br/>
		/// int: 'Int32' from Talladega.<br/>
		/// </remarks>
		public union MipMapCountUnion(IPlatformScalableInt, int);

		/// <remarks>
		/// CompositeTextureName: 'CString' in FC25, FC26, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26, Madden26.<br/>
		/// </remarks>
		string CompositeTextureName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompressedFormat: 'PlatformScalableFormat' in FC25, FC26, Madden25, Madden26, 'RenderFormat' in Talladega.<br/>
		/// Flags: Blittable in FC25, FC26, Madden25, Madden26, Blittable | LayoutImmutable in Talladega.<br/>
		/// </remarks>
		CompressedFormatUnion CompressedFormat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Width: 'PlatformScalableInt' in FC25, FC26, Madden25, Madden26, 'Int32' in Talladega.<br/>
		/// Flags: Blittable in FC25, FC26, Madden25, Madden26, Blittable | LayoutImmutable in Talladega.<br/>
		/// </remarks>
		WidthUnion Width
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Height: 'PlatformScalableInt' in FC25, FC26, Madden25, Madden26, 'Int32' in Talladega.<br/>
		/// Flags: Blittable in FC25, FC26, Madden25, Madden26, Blittable | LayoutImmutable in Talladega.<br/>
		/// </remarks>
		HeightUnion Height
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MipMapCount: 'PlatformScalableInt' in FC25, FC26, Madden25, Madden26, 'Int32' in Talladega.<br/>
		/// Flags: Blittable in FC25, FC26, Madden25, Madden26, Blittable | LayoutImmutable in Talladega.<br/>
		/// </remarks>
		MipMapCountUnion MipMapCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompressionQuality: 'UInt32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// </remarks>
		uint CompressionQuality
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryLane: 'Boolean' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// </remarks>
		bool SecondaryLane
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Compress: 'Boolean' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// </remarks>
		bool Compress
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReleasePrimaryLaneResources: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// </remarks>
		bool ReleasePrimaryLaneResources
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
