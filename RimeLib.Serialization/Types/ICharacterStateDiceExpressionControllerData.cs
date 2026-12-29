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
	/// CharacterStateDiceExpressionControllerData, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston.<br/>
	/// </remarks>
	public interface ICharacterStateDiceExpressionControllerData :
		ICharacterStateBaseControllerData
	{
		/// <remarks>
		/// AntController: 'AntRef' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca.<br/>
		/// </remarks>
		new IAntRef AntController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Expression: 'DiceExpression' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IDiceExpression? Expression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InArgs: 'ExpressionFunctionArgumentBinding' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { BoolArgs: null, IntArgs: null, FloatArgs: null, Vec3Args: null, TransformArgs: null } in Casablanca.<br/>
		/// </remarks>
		IExpressionFunctionArgumentBinding InArgs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutArgs: 'ExpressionFunctionArgumentBinding' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { BoolArgs: null, IntArgs: null, FloatArgs: null, Vec3Args: null, TransformArgs: null } in Casablanca.<br/>
		/// </remarks>
		IExpressionFunctionArgumentBinding OutArgs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TicksToRun: 'Int32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: -1 in Casablanca, Kingston.<br/>
		/// </remarks>
		int TicksToRun
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Feature: 'GameplaySingleFeature' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IGameplaySingleFeature? Feature
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
