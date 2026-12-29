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
	/// AutoPlayerInteractObjectiveEntityData, declared in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
	/// </remarks>
	public interface IAutoPlayerInteractObjectiveEntityData :
		IAutoPlayerObjectiveEntityData
	{
		/// <summary>
		/// The type of AutoPlayerInteractObjectiveEntityData.InteractInputAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// EntryInputAction: 'EntryInputAction' from Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston, Morrison, PVZGW3.<br/>
		/// int: 'Int32' from Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		public union InteractInputActionUnion(EntryInputAction, int);

		/// <remarks>
		/// InteractionEntityPosition: 'Vec3' in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 InteractionEntityPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractionPosition: 'Vec3' in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 InteractionPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractionStartRadius: 'Float32' in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0.0 in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float InteractionStartRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractInputAction: 'EntryInputAction' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston, Morrison, PVZGW3, 'Int32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 1573615674 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		InteractInputActionUnion InteractInputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryInteractionSearchRadius: 'Float32' in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0.0 in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float PrimaryInteractionSearchRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoldToInteractTime: 'Float32' in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0.0 in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float HoldToInteractTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InfiniteRetriesAfterObjectiveDone: 'Boolean' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Kingston, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Kingston, Morrison, PVZGW3, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Kingston, Morrison, PVZGW3.<br/>
		/// </remarks>
		bool InfiniteRetriesAfterObjectiveDone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldMoveToActionPosition: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool ShouldMoveToActionPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseZoom: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool UseZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequireAim: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool RequireAim
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsASpammingButtonAction: 'Boolean' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Kingston, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Kingston, Morrison, PVZGW3, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Kingston, Morrison, PVZGW3.<br/>
		/// </remarks>
		bool IsASpammingButtonAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsActionExclusive: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool IsActionExclusive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseRandomPathSpread: 'Boolean' in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Default: false in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool UseRandomPathSpread
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FindInteractTargetPosition: 'Boolean' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool FindInteractTargetPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0c70d4b3: 'Vec3' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec3 _field_0x0c70d4b3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xec0de5dd: 'Vec3' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec3 _field_0xec0de5dd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfc5dfea9: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.0 in Dingo.<br/>
		/// </remarks>
		float _field_0xfc5dfea9
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x684c1fae: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x684c1fae
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb35479fd: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.0 in Dingo.<br/>
		/// </remarks>
		float _field_0xb35479fd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
