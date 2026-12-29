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
	/// GameplayVolumeExpressionEntityData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IGameplayVolumeExpressionEntityData :
		IDiceExpressionWrapperEntityBaseData
	{
		/// <summary>
		/// The type of GameplayVolumeExpressionEntityData.Expression, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDiceExpressionGraphBase?: 'DiceExpressionGraphBase' from Glacier.<br/>
		/// IDiceExpression?: 'DiceExpression' from Kingston.<br/>
		/// </remarks>
		public union ExpressionUnion(IDiceExpressionGraphBase?, IDiceExpression?);

		/// <remarks>
		/// Expression: 'DiceExpressionGraphBase' in Glacier, 'DiceExpression' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ExpressionUnion Expression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1 in Glacier, Kingston.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlwaysExecute: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool AlwaysExecute
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
