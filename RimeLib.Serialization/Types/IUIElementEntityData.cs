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
	/// UIElementEntityData, declared in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IUIElementEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of UIElementEntityData.Color, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3: 'Vec3' from Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// IUIElementColor: 'UIElementColor' from DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		public union ColorUnion(IVec3, IUIElementColor);

		/// <summary>
		/// The type of UIElementEntityData.Size, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec2: 'Vec2' from Beyond, Contact, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// IUIElementSize: 'UIElementSize' from DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw, Whiteshark.<br/>
		/// </remarks>
		public union SizeUnion(IVec2, IUIElementSize);

		/// <remarks>
		/// Transform: 'LinearTransform' in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in FC26.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Color: 'Vec3' in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, 'UIElementColor' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, none in DAI, Havana, Jupiter, PVZGW1, Warsaw, Blittable in FC26.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } in DAI, Havana, Jupiter, PVZGW1, Warsaw, { x: 1.0, y: 1.0, z: 1.0 } in Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		ColorUnion Color
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformPivot: 'Vec3' in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in FC26.<br/>
		/// </remarks>
		IVec3 TransformPivot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstanceName: 'CString' in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, none in FC26.<br/>
		/// Default: "" in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string InstanceName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Expansion: 'UIElementRectExpansion' in Beyond, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: { X: 0.0, Y: 0.0, Width: 0.0, Height: 0.0 } in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IUIElementRectExpansion Expansion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Offset: 'UIElementOffset' in Beyond, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: { X: 0.0, Y: 0.0 } in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IUIElementOffset Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Anchor: 'UIElementAnchor' in Beyond, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: { X: 0.0, Y: 0.0 } in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IUIElementAnchor Anchor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Size: 'Vec2' in Beyond, Contact, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, 'UIElementSize' in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Blittable in DAI, FC26, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw, Whiteshark.<br/>
		/// Default: { X: 256.0, Y: 256.0 } in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw, Whiteshark, { x: 256.0, y: 256.0 } in Pamplona, Tunguska.<br/>
		/// </remarks>
		SizeUnion Size
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Position: 'UIElementOffset' in Beyond, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: { X: 0.0, Y: 0.0 } in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IUIElementOffset Position
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Alpha: 'Float32' in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Havana, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Genesis, Havana, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in FC26.<br/>
		/// Default: 1.0 in Genesis, Havana, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		float Alpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstanceNameHash: 'UInt32' in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in FC26.<br/>
		/// Default: 0 in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint InstanceNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LayoutMode: 'UILayoutMode' in Beyond, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in FC26.<br/>
		/// Default: 0 in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		UILayoutMode LayoutMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Visible: 'Boolean' in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in FC26.<br/>
		/// Default: true in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool Visible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UIElementTransform: 'UIElementTransform' in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark, none in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Default: { Rotation: { x: 0.0, y: 0.0, z: 0.0 }, RotationPivot: { x: 0.5, y: 0.5, z: 0.0 }, Z: 0.0, PropertyName: "" } in DAI, Havana, Jupiter, PVZGW1, Warsaw, { Rotation: { x: 0.0, y: 0.0, z: 0.0 }, RotationPivot: { x: 0.5, y: 0.5, z: 0.0 }, Z: 0.0 } in Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		IUIElementTransform UIElementTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Width: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// </remarks>
		float Width
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Height: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// </remarks>
		float Height
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreTransformInterpolation: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// </remarks>
		bool IgnoreTransformInterpolation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionOffset: 'Vec3' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IVec3 PositionOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationOffset: 'Vec3' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IVec3 RotationOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableTransformInterpolation: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// </remarks>
		bool DisableTransformInterpolation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Scale: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 1.0 in Havana.<br/>
		/// </remarks>
		float Scale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleAnchor: 'Vec2' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { x: 0.5, y: 0.5 } in Havana.<br/>
		/// </remarks>
		IVec2 ScaleAnchor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleAnchorScreenRelative: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool ScaleAnchorScreenRelative
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
