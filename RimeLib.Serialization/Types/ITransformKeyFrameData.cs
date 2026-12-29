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
	/// TransformKeyFrameData, declared in Casablanca, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Incom, Walrus, Blittable | ValueType in Kingston.<br/>
	/// </remarks>
	public interface ITransformKeyFrameData
	{
		/// <summary>
		/// The type of TransformKeyFrameData.Time, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Casablanca, Incom, Walrus.<br/>
		/// ushort: 'UInt16' from Kingston.<br/>
		/// </remarks>
		public union TimeUnion(uint, ushort);

		/// <remarks>
		/// TransAndScale: 'Vec4' in Casablanca, Incom.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Casablanca, Incom.<br/>
		/// </remarks>
		IVec4 TransAndScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rotation: 'Quat' in Casablanca, Incom.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 } in Casablanca, Incom.<br/>
		/// </remarks>
		IQuat Rotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Time: 'UInt32' in Casablanca, Incom, Walrus, 'UInt16' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		TimeUnion Time
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotX: 'Int16' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		short RotX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotY: 'Int16' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		short RotY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotZ: 'Int16' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		short RotZ
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleRotWAndExtraTranslationBits: 'UInt16' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		ushort ScaleRotWAndExtraTranslationBits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransX: 'UInt16' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		ushort TransX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransY: 'UInt16' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		ushort TransY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransZ: 'UInt16' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		ushort TransZ
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'LinearTransform' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Walrus.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Walrus.<br/>
		/// </remarks>
		ILinearTransform Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// On: 'Boolean' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: false in Walrus.<br/>
		/// </remarks>
		bool On
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
