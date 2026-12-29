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
	/// ClothDebugRendererSettings, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IClothDebugRendererSettings :
		IDataContainer
	{
		/// <remarks>
		/// PointIndexScale: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.35 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		float PointIndexScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColliderIndexScale: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.5 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		float ColliderIndexScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnchorMeshFaceColor: 'Vec4' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.38, y: 0.38, z: 0.38, w: 1.0 } in Beyond, Contact, Dingo, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 0.38, Y: 0.38, Z: 0.38, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 AnchorMeshFaceColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshColliderFaceColor: 'Vec4' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 0.0, w: 1.0 } in Beyond, Dingo, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, Talladega, { X: 1.0, Y: 1.0, Z: 0.0, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 MeshColliderFaceColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivationRadiusColor: 'Vec4' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.75, y: 0.35, z: 0.75, w: 0.3 } in Beyond, Dingo, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 0.75, Y: 0.35, Z: 0.75, w: 0.3 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 ActivationRadiusColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimMeshLineColor: 'Vec4' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 1.0, y: 0.0, z: 0.0, w: 1.0 } in Beyond, Contact, Dingo, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 1.0, Y: 0.0, Z: 0.0, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 SimMeshLineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreviousAnchorMeshFaceColor: 'Vec4' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.28, y: 0.58, z: 0.38, w: 1.0 } in Beyond, Dingo, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, Talladega, { X: 0.28, Y: 0.58, Z: 0.38, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 PreviousAnchorMeshFaceColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreviousSimMeshLineColor: 'Vec4' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 1.0, z: 1.0, w: 1.0 } in Beyond, Dingo, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, { X: 0.0, Y: 1.0, Z: 1.0, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 PreviousSimMeshLineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroundPlaneLineColor: 'Vec4' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 1.0, z: 0.0, w: 1.0 } in Beyond, Dingo, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, Talladega, { X: 0.0, Y: 1.0, Z: 0.0, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston, { x: 1.0, y: 0.0, z: 0.0, w: 1.0 } in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		IVec4 GroundPlaneLineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreviousAnchorMeshLineColor: 'Vec4' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.1, y: 1.0, z: 0.8, w: 1.0 } in Beyond, Dingo, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, Talladega, { X: 0.1, Y: 1.0, Z: 0.8, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 PreviousAnchorMeshLineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColliderIndexColor: 'Vec4' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 } in Beyond, Dingo, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, Talladega, { X: 1.0, Y: 1.0, Z: 1.0, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 ColliderIndexColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlaneColliderLineColor: 'Vec4' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 1.0, y: 0.0, z: 0.0, w: 1.0 } in Beyond, Dingo, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, { X: 1.0, Y: 0.0, Z: 0.0, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 PlaneColliderLineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContactFaceColor: 'Vec4' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.7, y: 0.9, z: 0.2, w: 1.0 } in Beyond, Dingo, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, { X: 0.7, Y: 0.9, Z: 0.2, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 ContactFaceColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PenetrationMeshLineColor: 'Vec4' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 1.0, w: 0.4 } in Beyond, Contact, Dingo, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 0.0, Y: 0.0, Z: 1.0, w: 0.4 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 PenetrationMeshLineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContactToPointLineColor: 'Vec4' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.7, y: 1.0, z: 0.2, w: 1.0 } in Beyond, Dingo, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, { X: 0.7, Y: 1.0, Z: 0.2, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 ContactToPointLineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SphereColliderFaceColor: 'Vec4' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.38, y: 0.38, z: 0.38, w: 1.0 } in Beyond, Contact, Dingo, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 0.38, Y: 0.38, Z: 0.38, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 SphereColliderFaceColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoxColliderFaceColor: 'Vec4' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 1.0, y: 0.78, z: 0.39, w: 1.0 } in Beyond, Contact, Dingo, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 1.0, Y: 0.78, Z: 0.39, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 BoxColliderFaceColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SphereColliderLineColor: 'Vec4' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.38, y: 0.38, z: 0.38, w: 1.0 } in Beyond, Contact, Dingo, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 0.38, Y: 0.38, Z: 0.38, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 SphereColliderLineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnchorMeshLineColor: 'Vec4' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 1.0, z: 0.0, w: 1.0 } in Beyond, Contact, Dingo, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 0.0, Y: 1.0, Z: 0.0, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 AnchorMeshLineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrozenColor: 'Vec4' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.7, y: 0.7, z: 0.7, w: 1.0 } in Beyond, Dingo, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, Talladega, { X: 0.7, Y: 0.7, Z: 0.7, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 FrozenColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoxColliderLineColor: 'Vec4' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 1.0, y: 0.78, z: 0.39, w: 1.0 } in Beyond, Contact, Dingo, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 1.0, Y: 0.78, Z: 0.39, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 BoxColliderLineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreviousSimMeshFaceColor: 'Vec4' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 1.0, y: 0.8, z: 0.8, w: 1.0 } in Beyond, Dingo, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, { X: 1.0, Y: 0.8, Z: 0.8, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 PreviousSimMeshFaceColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreviousPointIndexColor: 'Vec4' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.75, y: 0.75, z: 0.75, w: 1.0 } in Beyond, Dingo, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, Talladega, { X: 0.75, Y: 0.75, Z: 0.75, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 PreviousPointIndexColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TaperedCapsuleColliderLineColor: 'Vec4' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 0.39, w: 1.0 } in Beyond, Contact, Dingo, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 1.0, Y: 1.0, Z: 0.39, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 TaperedCapsuleColliderLineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshColliderLineColor: 'Vec4' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 0.0, w: 1.0 } in Beyond, Dingo, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, Talladega, { X: 1.0, Y: 1.0, Z: 0.0, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 MeshColliderLineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CapsuleColliderFaceColor: 'Vec4' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.39, y: 1.0, z: 1.0, w: 1.0 } in Beyond, Contact, Dingo, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 0.39, Y: 1.0, Z: 1.0, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 CapsuleColliderFaceColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimMeshFaceColor: 'Vec4' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.2, y: 0.2, z: 0.2, w: 1.0 } in Beyond, Contact, Dingo, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 0.2, Y: 0.2, Z: 0.2, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 SimMeshFaceColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContactLineColor: 'Vec4' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.7, y: 0.5, z: 1.0, w: 1.0 } in Beyond, Dingo, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, { X: 0.7, Y: 0.5, Z: 1.0, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 ContactLineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PenetrationMeshFaceColor: 'Vec4' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 1.0, w: 0.3 } in Beyond, Contact, Dingo, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 0.0, Y: 0.0, Z: 1.0, w: 0.3 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 PenetrationMeshFaceColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TaperedCapsuleColliderFaceColor: 'Vec4' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 0.39, w: 1.0 } in Beyond, Contact, Dingo, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 1.0, Y: 1.0, Z: 0.39, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 TaperedCapsuleColliderFaceColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentPointIndexColor: 'Vec4' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 } in Beyond, Dingo, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, Talladega, { X: 1.0, Y: 1.0, Z: 1.0, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 CurrentPointIndexColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClothPointColliderLineColor: 'Vec4' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.2, y: 0.5, z: 1.0, w: 1.0 } in Beyond, Dingo, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 0.2, Y: 0.5, Z: 1.0, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 ClothPointColliderLineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlaneColliderFaceColor: 'Vec4' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 1.0, y: 0.0, z: 0.0, w: 1.0 } in Beyond, Dingo, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, { X: 1.0, Y: 0.0, Z: 0.0, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 PlaneColliderFaceColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnchorDistanceMeshLineColor: 'Vec4' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.57, y: 0.79, z: 0.03, w: 0.4 } in Beyond, Contact, Dingo, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 0.57, Y: 0.79, Z: 0.03, w: 0.4 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 AnchorDistanceMeshLineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SolveParamsColor: 'Vec4' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 1.0, y: 0.6, z: 0.15, w: 1.0 } in Beyond, Dingo, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, Talladega, { X: 1.0, Y: 0.6, Z: 0.15, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 SolveParamsColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FullyAnchoredPointIndexColor: 'Vec4' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 1.0, z: 0.0, w: 1.0 } in Beyond, Dingo, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, Talladega, { X: 0.0, Y: 1.0, Z: 0.0, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 FullyAnchoredPointIndexColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnchorDistanceMeshFaceColor: 'Vec4' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.57, y: 0.79, z: 0.03, w: 0.3 } in Beyond, Contact, Dingo, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 0.57, Y: 0.79, Z: 0.03, w: 0.3 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 AnchorDistanceMeshFaceColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CapsuleColliderLineColor: 'Vec4' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.39, y: 1.0, z: 1.0, w: 1.0 } in Beyond, Contact, Dingo, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 0.39, Y: 1.0, Z: 1.0, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 CapsuleColliderLineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroundPlaneFaceColor: 'Vec4' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 1.0, z: 0.0, w: 1.0 } in Beyond, Dingo, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, Talladega, { X: 0.0, Y: 1.0, Z: 0.0, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 GroundPlaneFaceColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContactLineScale: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.01 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, 0.1 in PVZGW3, Roboto.<br/>
		/// </remarks>
		float ContactLineScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderDistance: 'Float32' in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: 20.0 in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		float RenderDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderWorld: 'Boolean' in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: false in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		bool RenderWorld
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderWorldStats: 'Boolean' in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: false in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		bool RenderWorldStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderClothInstanceStats: 'Boolean' in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: false in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		bool RenderClothInstanceStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderClothInstanceSimMesh: 'Boolean' in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: false in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		bool RenderClothInstanceSimMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderClothInstanceRenderMesh: 'Boolean' in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: false in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		bool RenderClothInstanceRenderMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderClothInstanceCollidables: 'Boolean' in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: false in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		bool RenderClothInstanceCollidables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderClothInstanceSkinning: 'Boolean' in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: false in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		bool RenderClothInstanceSkinning
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderClothInstanceParticles: 'Boolean' in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: false in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		bool RenderClothInstanceParticles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderClothInstancePreviousParticles: 'Boolean' in Casablanca, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska, Whiteshark.<br/>
		/// Default: false in Casablanca, Tunguska, Whiteshark.<br/>
		/// </remarks>
		bool RenderClothInstancePreviousParticles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderClothInstanceParticlesAabb: 'Boolean' in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: false in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		bool RenderClothInstanceParticlesAabb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderClothInstanceOperators: 'Boolean' in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: false in Casablanca, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		bool RenderClothInstanceOperators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderClothWorldPhantoms: 'Boolean' in Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: false in Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		bool RenderClothWorldPhantoms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderWorldCollidables: 'Boolean' in Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: false in Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		bool RenderWorldCollidables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterInteractionColliderFaceColor: 'Vec4' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: { x: 1.0, y: 0.1, z: 0.1, w: 1.0 } in Dingo, FC25, FC26, Madden25, Madden26, Morrison, { X: 1.0, Y: 0.1, Z: 0.1, w: 1.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec4 CharacterInteractionColliderFaceColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnchorMeshRetargetedLineColor: 'Vec4' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: { x: 1.0, y: 0.0, z: 1.0, w: 1.0 } in Dingo, FC25, FC26, Madden25, Madden26, Morrison, { X: 1.0, Y: 0.0, Z: 1.0, w: 1.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec4 AnchorMeshRetargetedLineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalColliderFaceColor: 'Vec4' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { x: 0.1, y: 0.68, z: 1.0, w: 1.0 } in Dingo, { X: 0.1, Y: 0.68, Z: 1.0, w: 1.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IVec4 GlobalColliderFaceColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalColliderLineColor: 'Vec4' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { x: 0.1, y: 0.68, z: 1.0, w: 1.0 } in Dingo, { X: 0.1, Y: 0.68, Z: 1.0, w: 1.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IVec4 GlobalColliderLineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterInteractionColliderLineColor: 'Vec4' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: { x: 1.0, y: 0.1, z: 0.1, w: 1.0 } in Dingo, FC25, FC26, Madden25, Madden26, Morrison, { X: 1.0, Y: 0.1, Z: 0.1, w: 1.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec4 CharacterInteractionColliderLineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalColliderFaceColor: 'Vec4' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: { x: 0.0, y: 1.0, z: 0.5, w: 1.0 } in Dingo, FC25, FC26, Madden25, Madden26, Morrison, { X: 0.0, Y: 1.0, Z: 0.5, w: 1.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec4 ExternalColliderFaceColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalColliderLineColor: 'Vec4' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: { x: 0.0, y: 1.0, z: 0.5, w: 1.0 } in Dingo, FC25, FC26, Madden25, Madden26, Morrison, { X: 0.0, Y: 1.0, Z: 0.5, w: 1.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec4 ExternalColliderLineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsInteractionColliderFaceColor: 'Vec4' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: { x: 0.1, y: 0.68, z: 1.0, w: 1.0 } in Dingo, FC25, FC26, Madden25, Madden26, Morrison, { X: 0.1, Y: 0.68, Z: 1.0, w: 1.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec4 PhysicsInteractionColliderFaceColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InternalColliderLineColor: 'Vec4' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 } in Dingo, FC25, FC26, Madden25, Madden26, Morrison, { X: 1.0, Y: 1.0, Z: 1.0, w: 1.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec4 InternalColliderLineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsInteractionColliderLineColor: 'Vec4' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: { x: 0.1, y: 0.68, z: 1.0, w: 1.0 } in Dingo, FC25, FC26, Madden25, Madden26, Morrison, { X: 0.1, Y: 0.68, Z: 1.0, w: 1.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec4 PhysicsInteractionColliderLineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InternalColliderFaceColor: 'Vec4' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 } in Dingo, FC25, FC26, Madden25, Madden26, Morrison, { X: 1.0, Y: 1.0, Z: 1.0, w: 1.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec4 InternalColliderFaceColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnchorMeshRetargetedFaceColor: 'Vec4' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: { x: 0.18, y: 0.88, z: 0.18, w: 1.0 } in Dingo, FC25, FC26, Madden25, Madden26, Morrison, { X: 0.18, Y: 0.88, Z: 0.18, w: 1.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec4 AnchorMeshRetargetedFaceColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PointSize: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0.02 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		float PointSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisabledGroundPlaneLineColor: 'Vec4' in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: { x: 0.5, y: 0.5, z: 0.5, w: 1.0 } in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		IVec4 DisabledGroundPlaneLineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
