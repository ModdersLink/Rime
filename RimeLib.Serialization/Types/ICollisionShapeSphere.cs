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
	/// CollisionShapeSphere, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// Default of CollisionShape.ShapeType: 1 in Beyond, Morrison.<br/>
	/// </remarks>
	public interface ICollisionShapeSphere :
		ICollisionShape
	{
		/// <summary>
		/// The type of CollisionShapeSphere.Angle, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Beyond.<br/>
		/// IFloatProvider?: 'FloatProvider' from Morrison.<br/>
		/// </remarks>
		public union AngleUnion(float, IFloatProvider?);

		/// <remarks>
		/// Radius: 'FloatProvider' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IFloatProvider? Radius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InnerRadius: 'FloatProvider' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IFloatProvider? InnerRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Depth: 'Float32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: -1.0 in Beyond, Morrison.<br/>
		/// </remarks>
		float Depth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Height: 'Float32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: -1.0 in Beyond, Morrison.<br/>
		/// </remarks>
		float Height
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Angle: 'Float32' in Beyond, 'FloatProvider' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, none in Morrison.<br/>
		/// Default: 360.0 in Beyond.<br/>
		/// </remarks>
		AngleUnion Angle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SliceAxis: 'CollisionTransformAxis' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 1 in Beyond, Morrison.<br/>
		/// </remarks>
		CollisionTransformAxis SliceAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnorePreviousFrameTransform: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool IgnorePreviousFrameTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
