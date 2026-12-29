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
	/// PlanarGrassManagerStaticState, declared in FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IPlanarGrassManagerStaticState
	{
		/// <summary>
		/// The type of PlanarGrassManagerStaticState.FieldFlagChanged0, which differs between games.
		/// </summary>
		/// <remarks>
		/// byte: 'UInt8' from FC25, Madden25.<br/>
		/// ushort: 'UInt16' from FC26, Madden26.<br/>
		/// </remarks>
		public union FieldFlagChanged0Union(byte, ushort);

		/// <remarks>
		/// FieldBakedLightMapsPassState: 'FieldBakedLightMapsPassState' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// Default: { BakedVisibilityProcessingShaderName: "", EnlightenProcessingShaderName: "", BakedVisibilityMapWidth: 0, EnlightenMapHeight: 0, BakedVisibilityMapHeight: 0, ProcessingPassIndex: 0, EnlightenMapWidth: 0, Valid: false } in FC25, Madden25, { EnlightenProcessingShaderInstanceKey: 0, EnlightenProcessingShaderName: "", BakedVisibilityProcessingShaderName: "", BakedVisibilityProcessingShaderInstanceKey: 0, BakedVisibilityMapWidth: 0, EnlightenMapHeight: 0, BakedVisibilityMapHeight: 0, EnlightenMapWidth: 0, ProcessingPassIndex: 0, Valid: false } in FC26, { EnlightenProcessingShaderName: "", EnlightenProcessingShaderInstanceKey: 0, EnlightenMapHeight: 0, EnlightenMapWidth: 0, ProcessingPassIndex: 0, Valid: false } in Madden26.<br/>
		/// </remarks>
		IFieldBakedLightMapsPassState FieldBakedLightMapsPassState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InfiniteGrassPassState: 'InfiniteGrassPassState' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// Default: { ProcessingShaderName: "", ProcessMapSize: 0, ProcessingPassIndex: 0, Valid: false } in FC25, Madden25, { ProcessingShaderInstanceKey: 0, ProcessingShaderName: "", ProcessMapSize: 0, ProcessingPassIndex: 0, Valid: false } in FC26, Madden26.<br/>
		/// </remarks>
		IInfiniteGrassPassState InfiniteGrassPassState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pitches: 'PlanarGrassPitch[]' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IPlanarGrassPitch> Pitches
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProcessingPasses: 'ProcessingPassState[]' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IProcessingPassState> ProcessingPasses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnlightenType: 'EnlightenType' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		EnlightenType EnlightenType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectLayers: 'Int32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		int ObjectLayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in FC25, Madden25, 'UInt16' in FC26, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		FieldFlagChanged0Union FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// worldTransform: 'LinearTransform' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in FC26.<br/>
		/// </remarks>
		ILinearTransform worldTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GrassEntityUID: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		int GrassEntityUID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecalParameter: 'ParamDbKeyData' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Data: null } in FC26.<br/>
		/// </remarks>
		IParamDbKeyData DecalParameter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldDivotMaskParameter: 'ParamDbKeyData' in FC26, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26.<br/>
		/// Default: { Data: null } in FC26, Madden26.<br/>
		/// </remarks>
		IParamDbKeyData FieldDivotMaskParameter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldColorParameter: 'ParamDbKeyData' in FC26, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26.<br/>
		/// Default: { Data: null } in FC26, Madden26.<br/>
		/// </remarks>
		IParamDbKeyData FieldColorParameter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParameterBlock: 'ParamDbBlockHandle' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IParamDbBlockHandle ParameterBlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
